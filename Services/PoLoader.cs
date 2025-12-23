using Karambolo.Common;
using Karambolo.PO;
using SupersetPoAuditor.Models;

namespace SupersetPoAuditor.Services;

public class PoLoader
{
    public POCatalog? Catalog { get; private set; }
    public List<TranslationEntry> Entries { get; private set; } = new();
    public string FilePath { get; private set; } = string.Empty;

    public Task<bool> LoadAsync(string filePath)
    {
        try
        {
            FilePath = filePath;
            var parser = new POParser();

            using var fileStream = File.OpenRead(filePath);
            using var reader = new StreamReader(fileStream);

            var result = parser.Parse(reader);

            if (!result.Success)
                return Task.FromResult(false);

            Catalog = result.Catalog;
            Entries = ParseEntries();

            return Task.FromResult(true);
        }
        catch
        {
            return Task.FromResult(false);
        }
    }

    private List<TranslationEntry> ParseEntries()
    {
        var entries = new List<TranslationEntry>();

        if (Catalog == null)
            return entries;

        int lineNumber = 0;

        foreach (var entry in Catalog)
        {
            lineNumber++;

            if (entry.Key.Id == null)
                continue;

            var translationEntry = new TranslationEntry
            {
                LineNumber = lineNumber,
                Key = entry.Key.ToString() ?? $"entry_{lineNumber}",
                Comments = entry.Comments?.Select(c => c.ToString() ?? string.Empty).ToList() ?? new(),
                ExtractedComments = new List<string>()
            };

            // Detectar se é entrada plural
            if (entry is POPluralEntry pluralEntry)
            {
                translationEntry.IsPlural = true;
                translationEntry.MsgId = pluralEntry.Key.Id ?? string.Empty;
                
                // Na Karambolo.PO, o msgid_plural está em uma propriedade específica do POPluralEntry
                // Vamos tentar diferentes abordagens
                string? msgidPlural = null;
                
                try
                {
                    // Abordagem 1: Propriedade direta (versões mais novas)
                    var entryType = pluralEntry.GetType();
                    var pluralIdProperty = entryType.GetProperty("PluralId");
                    if (pluralIdProperty != null)
                    {
                        msgidPlural = pluralIdProperty.GetValue(pluralEntry) as string;
                    }
                    
                    // Abordagem 2: Verificar na Key
                    if (string.IsNullOrEmpty(msgidPlural))
                    {
                        var keyType = pluralEntry.Key.GetType();
                        
                        // Tentar PluralId na Key
                        var keyPluralIdProp = keyType.GetProperty("PluralId");
                        if (keyPluralIdProp != null)
                        {
                            msgidPlural = keyPluralIdProp.GetValue(pluralEntry.Key) as string;
                        }
                        
                        // Tentar ContextId (usado em algumas versões antigas)
                        if (string.IsNullOrEmpty(msgidPlural))
                        {
                            var contextIdProp = keyType.GetProperty("ContextId");
                            if (contextIdProp != null)
                            {
                                msgidPlural = contextIdProp.GetValue(pluralEntry.Key) as string;
                            }
                        }
                    }
                    
                    // Abordagem 3: Listar todas as propriedades para debug
                    if (string.IsNullOrEmpty(msgidPlural))
                    {
                        var allProps = string.Join(", ", entryType.GetProperties().Select(p => p.Name));
                        var allKeyProps = string.Join(", ", pluralEntry.Key.GetType().GetProperties().Select(p => p.Name));
                        translationEntry.Reason = $"[DEBUG] Entry props: {allProps} | Key props: {allKeyProps}";
                    }
                }
                catch (Exception ex)
                {
                    translationEntry.Reason = $"[ERROR detectando plural]: {ex.Message}";
                }
                
                translationEntry.MsgIdPlural = msgidPlural;
                
                // Coletar todas as traduções plurais (msgstr[0], msgstr[1], ...)
                for (int i = 0; i < pluralEntry.Count; i++)
                {
                    translationEntry.OriginalPluralTranslations.Add(pluralEntry[i] ?? string.Empty);
                }
                
                // Para compatibilidade, colocar primeira tradução no OriginalMsgStr
                translationEntry.OriginalMsgStr = pluralEntry.Count > 0 ? pluralEntry[0] ?? string.Empty : string.Empty;
            }
            else
            {
                // Entrada singular (comportamento original)
                translationEntry.IsPlural = false;
                translationEntry.MsgId = entry.Key.Id;
                translationEntry.OriginalMsgStr = entry.Count > 0 ? entry[0] : string.Empty;
            }

            entries.Add(translationEntry);
        }

        return entries;
    }

    public async Task<bool> SaveAsync(string outputPath, List<TranslationEntry> entriesToUpdate)
    {
        try
        {
            if (Catalog == null)
                return false;

            // Salva APENAS NewTranslation (tradução do LLM ou editada manualmente)
            // Se NewTranslation estiver vazio, mantém o OriginalMsgStr (não altera)
            var updateDict = entriesToUpdate
                .Where(e => e.ApplyFix && !string.IsNullOrWhiteSpace(e.NewTranslation))
                .ToDictionary(e => e.Key, e => e.NewTranslation!);

            // Criar novo catálogo com as alterações
            var newCatalog = new POCatalog();

            // Copiar headers
            if (Catalog.HeaderComments != null)
                newCatalog.HeaderComments = Catalog.HeaderComments;
            if (Catalog.Headers != null)
            {
                newCatalog.Headers = new Dictionary<string, string>();
                foreach (var header in Catalog.Headers)
                    newCatalog.Headers[header.Key] = header.Value;
            }

            int lineNumber = 0;
            foreach (var entry in Catalog)
            {
                lineNumber++;
                var key = entry.Key.ToString() ?? $"entry_{lineNumber}";

                IPOEntry newEntry;

                // Copiar comentários (antes de criar a entrada)
                List<POComment>? comments = null;
                if (entry.Comments != null)
                {
                    comments = new List<POComment>();
                    foreach (var comment in entry.Comments)
                        comments.Add(comment);
                }

                // Verificar se é entrada plural
                if (entry is POPluralEntry pluralEntry)
                {
                    // Criar entrada plural
                    var newPluralEntry = new POPluralEntry(entry.Key);
                    
                    // Verificar se há nova tradução plural para aplicar
                    var translationEntry = entriesToUpdate.FirstOrDefault(e => e.Key == key);
                    if (translationEntry?.ApplyFix == true && translationEntry.NewPluralTranslations != null)
                    {
                        // Aplicar novas traduções plurais do LLM
                        foreach (var translation in translationEntry.NewPluralTranslations)
                            newPluralEntry.Add(translation);
                    }
                    else
                    {
                        // Manter traduções originais
                        for (int i = 0; i < pluralEntry.Count; i++)
                            newPluralEntry.Add(pluralEntry[i]);
                    }
                    
                    newEntry = newPluralEntry;
                }
                else
                {
                    // Entrada singular (comportamento original)
                    var newSingularEntry = new POSingularEntry(entry.Key);
                    
                    // Aplicar tradução (original ou atualizada)
                    if (updateDict.TryGetValue(key, out var newMsgStr))
                    {
                        newSingularEntry.Translation = newMsgStr;
                    }
                    else
                    {
                        // Manter tradução original
                        if (entry.Count > 0)
                            newSingularEntry.Translation = entry[0];
                    }
                    
                    newEntry = newSingularEntry;
                }

                // Aplicar comentários
                if (comments != null)
                    newEntry.Comments = comments;

                newCatalog.Add(newEntry);
            }

            var generator = new POGenerator(new POGeneratorSettings { IgnoreEncoding = true });
            await using var fileStream = File.Create(outputPath);
            await using var writer = new StreamWriter(fileStream, System.Text.Encoding.UTF8);
            generator.Generate(writer, newCatalog);

            return true;
        }
        catch (Exception ex)
        {
            throw new Exception($"Erro ao salvar arquivo: {ex.Message}", ex);
        }
    }
}

