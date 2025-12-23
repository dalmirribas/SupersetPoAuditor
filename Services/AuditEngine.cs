using SupersetPoAuditor.Models;
using SupersetPoAuditor.Utils;

namespace SupersetPoAuditor.Services;

public class AuditEngine
{
    private readonly SemaphoreSlim _rateLimiter = new(3, 3);
    private LibreTranslateClient? _libreClient;
    private OpenRouterClient? _openRouterClient;
    private double _similarityThreshold = 0.55;
    private bool _useLibreTranslate = false;
    private int _suspiciousRepetitionThreshold = 5;

    public event Action<string>? OnLog;
    public event Action<int, int>? OnProgress;

    public void Configure(string? libreUrl, bool useLibre, double similarityThreshold, string openRouterKey, string model)
    {
        if (!string.IsNullOrWhiteSpace(libreUrl) && useLibre)
        {
            _libreClient = new LibreTranslateClient(libreUrl);
            _useLibreTranslate = true;
        }
        else
        {
            _useLibreTranslate = false;
        }

        _similarityThreshold = similarityThreshold;
        _openRouterClient = new OpenRouterClient(openRouterKey, model);
    }

    public async Task<List<TranslationEntry>> AuditAsync(List<TranslationEntry> entries, CancellationToken cancellationToken)
    {
        Log("Iniciando auditoria...");

        // Step 1: Filter and validate
        var candidates = PreFilter(entries);
        Log($"Pré-filtro: {candidates.Count} de {entries.Count} candidatos a revisão");

        // Step 2: Check for suspicious repetitions
        CheckSuspiciousRepetitions(candidates);

        // Step 3: LibreTranslate triagem (se habilitado)
        if (_useLibreTranslate && _libreClient != null)
        {
            candidates = await LibreTranslateTriageAsync(candidates, cancellationToken);
            Log($"Após triagem LibreTranslate: {candidates.Count} candidatos restantes");
        }

        // Step 4: LLM audit
        if (_openRouterClient != null && candidates.Count > 0)
        {
            await LlmAuditAsync(candidates, cancellationToken);
        }

        Log("Auditoria concluída.");
        return entries;
    }

    private List<TranslationEntry> PreFilter(List<TranslationEntry> entries)
    {
        var candidates = new List<TranslationEntry>();

        foreach (var entry in entries)
        {
            // Ignore short msgids
            if (entry.MsgId.Trim().Length <= 3)
                continue;

            // Check if msgstr is empty
            if (string.IsNullOrWhiteSpace(entry.OriginalMsgStr))
            {
                entry.Reason = "msgstr vazio";
                entry.ShouldFix = true;
                candidates.Add(entry);
                continue;
            }

            // Validate placeholders
            if (!PlaceholderValidator.ValidatePlaceholders(entry.MsgId, entry.OriginalMsgStr, out var missing, out var extra))
            {
                var issues = new List<string>();
                if (missing.Count > 0)
                    issues.Add($"faltando: {string.Join(", ", missing)}");
                if (extra.Count > 0)
                    issues.Add($"extra: {string.Join(", ", extra)}");

                entry.Reason = $"Placeholders inválidos ({string.Join("; ", issues)})";
                entry.ShouldFix = true;
                candidates.Add(entry);
            }
        }

        return candidates;
    }

    private void CheckSuspiciousRepetitions(List<TranslationEntry> candidates)
    {
        var msgStrCounts = new Dictionary<string, int>();

        foreach (var entry in candidates)
        {
            var msgStr = entry.OriginalMsgStr.Trim();
            if (string.IsNullOrEmpty(msgStr))
                continue;

            if (!msgStrCounts.ContainsKey(msgStr))
                msgStrCounts[msgStr] = 0;

            msgStrCounts[msgStr]++;
        }

        foreach (var entry in candidates)
        {
            var msgStr = entry.OriginalMsgStr.Trim();
            if (msgStrCounts.TryGetValue(msgStr, out var count) && count >= _suspiciousRepetitionThreshold)
            {
                if (string.IsNullOrEmpty(entry.Reason))
                {
                    entry.Reason = $"Repetição suspeita ({count}x)";
                    entry.ShouldFix = true;
                }
            }
        }
    }

    private async Task<List<TranslationEntry>> LibreTranslateTriageAsync(List<TranslationEntry> candidates, CancellationToken cancellationToken)
    {
        var remaining = new List<TranslationEntry>();

        int processed = 0;
        foreach (var entry in candidates)
        {
            if (cancellationToken.IsCancellationRequested)
                break;

            // If already flagged for other reasons, keep it
            if (!string.IsNullOrEmpty(entry.Reason))
            {
                remaining.Add(entry);
                processed++;
                OnProgress?.Invoke(processed, candidates.Count);
                continue;
            }

            var baseline = await _libreClient!.TranslateAsync(entry.MsgId, cancellationToken);
            if (baseline == null)
            {
                remaining.Add(entry);
                processed++;
                OnProgress?.Invoke(processed, candidates.Count);
                continue;
            }

            var similarity = SimilarityCalculator.CalculateLevenshteinRatio(entry.OriginalMsgStr, baseline);

            if (similarity < _similarityThreshold)
            {
                entry.Reason = $"Similaridade baixa ({similarity:F2})";
                entry.ShouldFix = true;
                remaining.Add(entry);
            }

            processed++;
            OnProgress?.Invoke(processed, candidates.Count);
        }

        return remaining;
    }

    private async Task LlmAuditAsync(List<TranslationEntry> candidates, CancellationToken cancellationToken)
    {
        int processed = 0;
        var tasks = candidates.Select(async entry =>
        {
            await _rateLimiter.WaitAsync(cancellationToken);
            try
            {
                var result = await _openRouterClient!.AuditTranslationAsync(entry.MsgId, entry.OriginalMsgStr, cancellationToken);

                if (result != null)
                {
                    if (result.Fix)
                    {
                        // Usar GetSingleMsgstr() para obter a string (ignorando plurais por enquanto no AuditEngine)
                        entry.SuggestedMsgStr = result.GetSingleMsgstr();
                        entry.Reason = string.IsNullOrEmpty(entry.Reason) ? result.Reason : $"{entry.Reason}; {result.Reason}";
                        entry.ShouldFix = true;
                        entry.ApplyFix = true;
                    }
                    else
                    {
                        // LLM says it's ok, clear previous flags if they were only heuristic
                        if (entry.Reason?.Contains("Repetição suspeita") == true || entry.Reason?.Contains("Similaridade baixa") == true)
                        {
                            entry.Reason = "OK (validado por LLM)";
                            entry.ShouldFix = false;
                        }
                    }
                }

                Interlocked.Increment(ref processed);
                OnProgress?.Invoke(processed, candidates.Count);
            }
            finally
            {
                _rateLimiter.Release();
            }
        });

        await Task.WhenAll(tasks);
    }

    private void Log(string message)
    {
        OnLog?.Invoke($"[{DateTime.Now:HH:mm:ss}] {message}");
    }
}

