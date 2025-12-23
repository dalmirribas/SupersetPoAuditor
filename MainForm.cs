using SupersetPoAuditor.Models;
using SupersetPoAuditor.Services;
using SupersetPoAuditor.Utils;
using System.ComponentModel;
using System.Text.Json;

namespace SupersetPoAuditor;

public partial class MainForm : Form
{
    private PoLoader _poLoader = new();
    private AuditEngine _auditEngine = new();
    private CancellationTokenSource? _cancellationTokenSource;
    private BindingList<TranslationEntry> _resultsBinding = new();
    private string _apiKey = "";
    private string _model = "google/gemini-2.0-flash-exp";
    private string _customPrompt = "";
    private int _batchSize = 1;
    private string _libreUrl = "http://localhost:5000";
    private bool _useLibre = false;
    private decimal _similarityThreshold = 0.9m;
    private IssueSeverity _currentFilter = IssueSeverity.None;
    private List<TranslationEntry> _allCandidates = new();
    private bool _showAllEntries = false;
    private bool _filterEmptyTranslation = false;

    public MainForm()
    {
        InitializeComponent();
        LoadConfig();
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        SetupDataGridView();
        _auditEngine.OnLog += Log;
        _auditEngine.OnProgress += UpdateProgress;
    }

    private void SetupDataGridView()
    {
        gridResults.AutoGenerateColumns = false;
        gridResults.DataSource = _resultsBinding;
        gridResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

        gridResults.Columns.Add(new DataGridViewTextBoxColumn 
        { 
            DataPropertyName = "LineNumber", 
            HeaderText = "Linha", 
            Width = 70, 
            ReadOnly = true,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
        });
        
        gridResults.Columns.Add(new DataGridViewTextBoxColumn 
        { 
            DataPropertyName = "MsgId", 
            HeaderText = "msgid (original)", 
            Width = 230, 
            ReadOnly = true 
        });
        
        gridResults.Columns.Add(new DataGridViewTextBoxColumn 
        { 
            DataPropertyName = "MsgIdPlural", 
            HeaderText = "msgid_plural", 
            Width = 150, 
            ReadOnly = true,
            DefaultCellStyle = new DataGridViewCellStyle { ForeColor = Color.DarkBlue, Font = new Font(gridResults.Font, FontStyle.Italic) }
        });
        
        gridResults.Columns.Add(new DataGridViewTextBoxColumn 
        { 
            DataPropertyName = "OriginalMsgStr", 
            HeaderText = "msgstr atual", 
            Width = 200, 
            ReadOnly = true 
        });
        
        gridResults.Columns.Add(new DataGridViewTextBoxColumn 
        { 
            DataPropertyName = "SuggestedMsgStr", 
            HeaderText = "Sugestão (Triagem)", 
            Width = 200, 
            ReadOnly = true,
            DefaultCellStyle = new DataGridViewCellStyle { ForeColor = Color.DarkOrange, Font = new Font(gridResults.Font, FontStyle.Italic) }
        });
        
        gridResults.Columns.Add(new DataGridViewTextBoxColumn 
        { 
            DataPropertyName = "NewTranslation", 
            HeaderText = "Nova Tradução (LLM)", 
            Width = 200, 
            ReadOnly = true,
            DefaultCellStyle = new DataGridViewCellStyle { ForeColor = Color.DarkGreen, Font = new Font(gridResults.Font, FontStyle.Bold) }
        });
        
        var similarityColumn = new DataGridViewTextBoxColumn 
        { 
            DataPropertyName = "Similarity", 
            HeaderText = "Similaridade", 
            Width = 90, 
            ReadOnly = true,
            DefaultCellStyle = new DataGridViewCellStyle 
            { 
                Alignment = DataGridViewContentAlignment.MiddleCenter,
                Format = "0.00",
                ForeColor = Color.DarkMagenta,
                Font = new Font(gridResults.Font, FontStyle.Bold)
            }
        };
        gridResults.Columns.Add(similarityColumn);
        
        gridResults.Columns.Add(new DataGridViewTextBoxColumn 
        { 
            DataPropertyName = "Reason", 
            HeaderText = "Motivo", 
            Width = 150, 
            ReadOnly = true,
            DefaultCellStyle = new DataGridViewCellStyle { ForeColor = Color.DarkBlue }
        });
        
        gridResults.Columns.Add(new DataGridViewCheckBoxColumn 
        { 
            DataPropertyName = "ApplyFix", 
            HeaderText = "Aplicar", 
            Width = 70,
            TrueValue = true,
            FalseValue = false
        });
    }

    private void BtnSelectAll_Click(object? sender, EventArgs e)
    {
        foreach (var entry in _resultsBinding)
        {
            entry.ApplyFix = true;
        }
        gridResults.Refresh();
        UpdateStatistics();
        Log($"Todas as {_resultsBinding.Count} entradas marcadas.");
    }

    private void BtnSelectNone_Click(object? sender, EventArgs e)
    {
        foreach (var entry in _resultsBinding)
        {
            entry.ApplyFix = false;
        }
        gridResults.Refresh();
        UpdateStatistics();
        Log("Todas as entradas desmarcadas.");
    }

    private async void BtnExecute_Click(object? sender, EventArgs e)
    {
        var toProcess = _resultsBinding.Where(e => e.ApplyFix).ToList();
        
        if (toProcess.Count == 0)
        {
            MessageBox.Show("Nenhuma entrada marcada para processar.\n\nMarque as entradas desejadas e tente novamente.", "Seleção Vazia", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (string.IsNullOrWhiteSpace(_apiKey))
        {
            MessageBox.Show("Configure o OpenRouter primeiro (botão ⚙ Configurar).", "Configuração Necessária", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _cancellationTokenSource = new CancellationTokenSource();
        SetUIState(analyzing: true);
        btnExecute.Enabled = false;

        try
        {
            // Separar singulares e plurais para processamento especializado
            var singulares = toProcess.Where(e => !e.IsPlural).ToList();
            var plurais = toProcess.Where(e => e.IsPlural).ToList();
            
            Log($"📊 Total: {toProcess.Count} entradas | Singulares: {singulares.Count} | Plurais: {plurais.Count}");
            lblProgressLabel.Text = $"Traduzindo com LLM...";
            
            var openRouterClient = new OpenRouterClient(_apiKey, _model, string.IsNullOrWhiteSpace(_customPrompt) ? null : _customPrompt);
            openRouterClient.OnLog += Log;
            
            int processed = 0;

            // ===== PROCESSAR SINGULARES =====
            if (singulares.Count > 0)
            {
                Log($"🔄 Processando {singulares.Count} entradas SINGULARES...");
                
                if (_batchSize > 1 && singulares.Count > 1)
                {
                    // Processamento em lotes (singulares)
                    Log($"📦 Modo lote ativado: {_batchSize} entradas por requisição");
                    
                    for (int i = 0; i < singulares.Count; i += _batchSize)
                    {
                        if (_cancellationTokenSource.Token.IsCancellationRequested)
                            break;

                        var batch = singulares.Skip(i).Take(_batchSize).ToList();
                        var batchData = batch.Select(e => (e.MsgId, e.OriginalMsgStr, e.Key)).ToList();
                        
                        Log($"📦 Lote singular {(i / _batchSize) + 1}: {batch.Count} entradas...");
                        
                        var batchResults = await openRouterClient.AuditTranslationBatchAsync(batchData, _cancellationTokenSource.Token);
                        
                        foreach (var result in batchResults)
                        {
                            var entry = batch.FirstOrDefault(e => e.Key == result.Key);
                            if (entry != null && result.Response != null)
                            {
                                if (result.Response.Fix)
                                {
                                    entry.NewTranslation = result.Response.GetSingleMsgstr();
                                    entry.Reason = (string.IsNullOrEmpty(entry.Reason) ? "" : entry.Reason + " | ") + $"LLM: {result.Response.Reason}";
                                    entry.ShouldFix = true;
                                }
                                else
                                {
                                    entry.Reason = (string.IsNullOrEmpty(entry.Reason) ? "" : entry.Reason + " | ") + "LLM: OK";
                                    entry.NewTranslation = null;
                                    entry.ShouldFix = false;
                                }
                            }
                        }

                        processed += batch.Count;
                        UpdateProgress(processed, toProcess.Count);
                        
                        // Rate limiting: pequeno delay entre lotes
                        if (i + _batchSize < singulares.Count)
                            await Task.Delay(500, _cancellationTokenSource.Token);
                    }
                }
                else
                {
                    // Processamento individual (singulares)
                    foreach (var entry in singulares)
                    {
                        if (_cancellationTokenSource.Token.IsCancellationRequested)
                            break;

                        Log($"Traduzindo linha {entry.LineNumber}: {TruncateText(entry.MsgId, 50)}");
                        
                        var result = await openRouterClient.AuditTranslationAsync(entry.MsgId, entry.OriginalMsgStr, _cancellationTokenSource.Token);
                        
                        if (result != null && result.Fix)
                        {
                            entry.NewTranslation = result.GetSingleMsgstr();
                            entry.Reason = (string.IsNullOrEmpty(entry.Reason) ? "" : entry.Reason + " | ") + $"LLM: {result.Reason}";
                            entry.ShouldFix = true;
                        }
                        else if (result != null && !result.Fix)
                        {
                            entry.Reason = (string.IsNullOrEmpty(entry.Reason) ? "" : entry.Reason + " | ") + "LLM: OK";
                            entry.NewTranslation = null;
                            entry.ShouldFix = false;
                        }

                        processed++;
                        UpdateProgress(processed, toProcess.Count);
                    }
                }
            }

            // ===== PROCESSAR PLURAIS =====
            if (plurais.Count > 0)
            {
                Log($"🔄 Processando {plurais.Count} entradas PLURAIS...");
                
                if (_batchSize > 1 && plurais.Count >= 5)
                {
                    // Processamento em lotes (plurais) - só se tiver 5 ou mais
                    Log($"📦 Modo lote plural ativado: {_batchSize} entradas por requisição");
                    
                    for (int i = 0; i < plurais.Count; i += _batchSize)
                    {
                        if (_cancellationTokenSource.Token.IsCancellationRequested)
                            break;

                        var batch = plurais.Skip(i).Take(_batchSize).ToList();
                        var batchData = batch.Select(e => (e.MsgId, e.MsgIdPlural ?? "", e.Key)).ToList();
                        
                        Log($"📦 Lote plural {(i / _batchSize) + 1}: {batch.Count} entradas...");
                        
                        var batchResults = await openRouterClient.AuditPluralTranslationBatchAsync(batchData, _cancellationTokenSource.Token);
                        
                        foreach (var result in batchResults)
                        {
                            var entry = batch.FirstOrDefault(e => e.Key == result.Key);
                            if (entry != null && result.Response != null)
                            {
                                if (result.Response.Fix)
                                {
                                    entry.NewPluralTranslations = result.Response.GetPluralMsgstr();
                                    entry.NewTranslation = entry.NewPluralTranslations?.FirstOrDefault();
                                    entry.Reason = (string.IsNullOrEmpty(entry.Reason) ? "" : entry.Reason + " | ") + $"LLM: {result.Response.Reason}";
                                    entry.ShouldFix = true;
                                }
                                else
                                {
                                    entry.Reason = (string.IsNullOrEmpty(entry.Reason) ? "" : entry.Reason + " | ") + "LLM: OK";
                                    entry.NewTranslation = null;
                                    entry.NewPluralTranslations = null;
                                    entry.ShouldFix = false;
                                }
                            }
                        }

                        processed += batch.Count;
                        UpdateProgress(processed, toProcess.Count);
                        
                        // Rate limiting: pequeno delay entre lotes
                        if (i + _batchSize < plurais.Count)
                            await Task.Delay(500, _cancellationTokenSource.Token);
                    }
                }
                else
                {
                    // Processamento individual (plurais) - para poucos plurais
                    foreach (var entry in plurais)
                    {
                        if (_cancellationTokenSource.Token.IsCancellationRequested)
                            break;

                        Log($"Traduzindo plural linha {entry.LineNumber}: {TruncateText(entry.MsgId, 30)}");
                        Log($"  ↳ SG: \"{TruncateText(entry.MsgId, 40)}\" | PL: \"{TruncateText(entry.MsgIdPlural ?? "", 40)}\"");
                        
                        var result = await openRouterClient.AuditPluralTranslationAsync(entry.MsgId, entry.MsgIdPlural ?? "", _cancellationTokenSource.Token);
                        
                        if (result != null && result.Fix)
                        {
                            entry.NewPluralTranslations = result.GetPluralMsgstr();
                            entry.NewTranslation = entry.NewPluralTranslations?.FirstOrDefault();
                            entry.Reason = (string.IsNullOrEmpty(entry.Reason) ? "" : entry.Reason + " | ") + $"LLM: {result.Reason}";
                            entry.ShouldFix = true;
                        }
                        else if (result != null && !result.Fix)
                        {
                            entry.Reason = (string.IsNullOrEmpty(entry.Reason) ? "" : entry.Reason + " | ") + "LLM: OK";
                            entry.NewTranslation = null;
                            entry.NewPluralTranslations = null;
                            entry.ShouldFix = false;
                        }

                        processed++;
                        UpdateProgress(processed, toProcess.Count);
                    }
                }
            }

            gridResults.Refresh();
            
            var withTranslations = toProcess.Count(e => e.ShouldFix && !string.IsNullOrEmpty(e.NewTranslation));
            Log($"Execução concluída. {withTranslations} traduções geradas pelo LLM.");
            lblProgressLabel.Text = $"Execução concluída";
            lblStatus.Text = $"✓ {withTranslations} traduções prontas. Revise e clique em 'Salvar'.";

            if (withTranslations > 0)
            {
                btnSave.Enabled = !chkDryRun.Checked;
            }
        }
        catch (OperationCanceledException)
        {
            Log("Execução cancelada.");
            lblProgressLabel.Text = "Cancelado pelo usuário";
            lblStatus.Text = "⚠ Execução cancelada";
        }
        catch (Exception ex)
        {
            Log($"Erro: {ex.Message}");
            lblProgressLabel.Text = "Erro na execução";
            lblStatus.Text = $"❌ Erro: {ex.Message}";
            MessageBox.Show($"Erro durante execução: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetUIState(analyzing: false);
            btnExecute.Enabled = _resultsBinding.Count > 0;
        }
    }

    private string TruncateText(string text, int maxLength)
    {
        if (string.IsNullOrEmpty(text) || text.Length <= maxLength)
            return text;
        return text.Substring(0, maxLength) + "...";
    }

    private void BtnConfig_Click(object? sender, EventArgs e)
    {
        using var configForm = new ConfigForm();
        if (configForm.ShowDialog() == DialogResult.OK)
        {
            LoadConfig();
            Log("Configurações atualizadas e salvas.");
        }
    }

    private void LoadConfig()
    {
        try
        {
            const string configFile = "config.json";
            if (File.Exists(configFile))
            {
                var json = File.ReadAllText(configFile);
                var config = JsonSerializer.Deserialize<ConfigData>(json);
                
                if (config != null)
                {
                    _apiKey = config.ApiKey ?? "";
                    _model = config.Model ?? "google/gemini-2.0-flash-exp";
                    _customPrompt = config.CustomPrompt ?? "";
                    _batchSize = config.BatchSize > 0 ? config.BatchSize : 1;
                    _libreUrl = config.LibreUrl ?? "http://localhost:5000";
                    _useLibre = config.UseLibre;
                    _similarityThreshold = config.SimilarityThreshold;
                }
            }
        }
        catch { }
    }

    private class ConfigData
    {
        public string? ApiKey { get; set; }
        public string? Model { get; set; }
        public string? CustomPrompt { get; set; }
        public int BatchSize { get; set; }
        public string? LibreUrl { get; set; }
        public bool UseLibre { get; set; }
        public decimal SimilarityThreshold { get; set; }
    }

    private List<TranslationEntry> PreFilterLocal(List<TranslationEntry> entries)
    {
        var candidates = new List<TranslationEntry>();

        foreach (var entry in entries)
        {
            if (entry.MsgId.Trim().Length <= 3)
                continue;

            // Critical: msgstr vazio
            if (string.IsNullOrWhiteSpace(entry.OriginalMsgStr))
            {
                entry.Reason = "🔴 msgstr vazio";
                entry.Severity = IssueSeverity.Critical;
                entry.ShouldFix = true;
                candidates.Add(entry);
                continue;
            }

            // Critical: Placeholders inválidos
            if (!PlaceholderValidator.ValidatePlaceholders(entry.MsgId, entry.OriginalMsgStr, out var missing, out var extra))
            {
                var issues = new List<string>();
                if (missing.Count() > 0)
                    issues.Add($"faltando: {string.Join(", ", missing)}");
                if (extra.Count() > 0)
                    issues.Add($"extra: {string.Join(", ", extra)}");

                entry.Reason = $"🔴 Placeholders ({string.Join("; ", issues)})";
                entry.Severity = IssueSeverity.Critical;
                entry.ShouldFix = true;
                candidates.Add(entry);
                continue;
            }

            // High: Contém muito inglês
            if (ContainsEnglishWords(entry.OriginalMsgStr))
            {
                entry.Reason = "🟠 Possível inglês não traduzido";
                entry.Severity = IssueSeverity.High;
                entry.ShouldFix = true;
                candidates.Add(entry);
            }
        }

        return candidates;
    }

    private bool ContainsEnglishWords(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return false;
        
        var lowerText = text.ToLower();
        var englishWords = new[] { 
            "query", "delete", "execute", "run", "select", "update", 
            "database", "table", "column", "dashboard", "chart", "filter"
        };
        
        return englishWords.Any(word => lowerText.Contains(word));
    }

    private async Task<List<TranslationEntry>> LibreTranslateTriageInBatches(List<TranslationEntry> entries, CancellationToken cancellationToken)
    {
        var problems = new List<TranslationEntry>();
        var libreClient = new LibreTranslateClient(_libreUrl);
        
        const int batchSize = 100;
        int totalProcessed = 0;

        for (int i = 0; i < entries.Count; i += batchSize)
        {
            if (cancellationToken.IsCancellationRequested)
                break;

            var batch = entries.Skip(i).Take(batchSize).ToList();
            
            foreach (var entry in batch)
            {
                if (cancellationToken.IsCancellationRequested)
                    break;

                try
                {
                    // LibreTranslate traduz o msgid (inglês) para português
                    // Esta é a "fonte da verdade" - como DEVERIA ser traduzido
                    var expectedTranslation = await libreClient.TranslateAsync(entry.MsgId, cancellationToken);
                    
                    if (expectedTranslation != null)
                    {
                        // Compara: tradução esperada vs tradução atual
                        var similarity = SimilarityCalculator.CalculateLevenshteinRatio(
                            entry.OriginalMsgStr, 
                            expectedTranslation
                        );

                        // Armazena a similaridade para exibição e ordenação
                        entry.Similarity = similarity;
                        entry.SuggestedMsgStr = expectedTranslation;

                        // Categoriza por nível de diferença
                        if (similarity < 0.30)
                        {
                            entry.Reason = "🔴 Muito incorreta";
                            entry.Severity = IssueSeverity.Critical;
                            entry.ShouldFix = true;
                            problems.Add(entry);
                        }
                        else if (similarity < 0.50)
                        {
                            entry.Reason = "🟠 Incorreta";
                            entry.Severity = IssueSeverity.High;
                            entry.ShouldFix = true;
                            problems.Add(entry);
                        }
                        else if (similarity < (double)_similarityThreshold)
                        {
                            entry.Reason = "🟡 Pode melhorar";
                            entry.Severity = IssueSeverity.Medium;
                            entry.ShouldFix = true;
                            problems.Add(entry);
                        }
                        
                        // Log detalhado apenas para problemas detectados
                        if (similarity < (double)_similarityThreshold)
                        {
                            Log($"  → Linha {entry.LineNumber}: '{TruncateText(entry.MsgId, 25)}' | " +
                                $"Similaridade: {similarity:F2} | " +
                                $"Esperado: '{TruncateText(expectedTranslation, 30)}'");
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Ignora erros individuais para não parar o processamento
                    Log($"  ⚠ Erro linha {entry.LineNumber}: {ex.Message}");
                }

                totalProcessed++;
            }

            UpdateProgress(totalProcessed, entries.Count);
            Log($"LibreTranslate: {totalProcessed}/{entries.Count} processadas ({problems.Count} problemas)");
        }

        return problems;
    }

    private void ApplyFilter(IssueSeverity filter)
    {
        _currentFilter = filter;
        _showAllEntries = false;
        RefreshGrid();
    }

    private void BtnShowAll_Click(object? sender, EventArgs e)
    {
        _showAllEntries = true;
        _currentFilter = IssueSeverity.None;
        _filterEmptyTranslation = false;
        RefreshGrid();
    }

    private void BtnApplySuggestions_Click(object? sender, EventArgs e)
    {
        var selectedRows = gridResults.SelectedRows.Cast<DataGridViewRow>().ToList();
        
        if (selectedRows.Count == 0)
        {
            MessageBox.Show("Selecione as linhas onde deseja aplicar as sugestões do LibreTranslate.\n\n" +
                          "Dica: Use Ctrl+Click para selecionar múltiplas linhas.", 
                          "Nenhuma Linha Selecionada", 
                          MessageBoxButtons.OK, 
                          MessageBoxIcon.Information);
            return;
        }

        int applied = 0;
        foreach (DataGridViewRow row in selectedRows)
        {
            if (row.DataBoundItem is TranslationEntry entry)
            {
                if (!string.IsNullOrWhiteSpace(entry.SuggestedMsgStr))
                {
                    entry.NewTranslation = entry.SuggestedMsgStr;
                    entry.ApplyFix = true;
                    applied++;
                }
            }
        }

        gridResults.Refresh();
        UpdateStatistics();
        Log($"✓ Aplicadas {applied} sugestões do LibreTranslate em 'Nova Tradução'");
        
        if (applied > 0)
        {
            MessageBox.Show($"✓ {applied} sugestões aplicadas!\n\n" +
                          "As sugestões do LibreTranslate foram copiadas para 'Nova Tradução (LLM)'.\n" +
                          "Revise e clique em 'Salvar' quando estiver pronto.", 
                          "Sugestões Aplicadas", 
                          MessageBoxButtons.OK, 
                          MessageBoxIcon.Information);
        }
    }

    private void ApplyEmptyFilter()
    {
        _filterEmptyTranslation = true;
        _showAllEntries = true;
        _currentFilter = IssueSeverity.None;
        RefreshGrid();
    }

    private void RefreshGrid()
    {
        _resultsBinding.Clear();

        var source = _showAllEntries ? _poLoader.Entries : _allCandidates;
        
        var filtered = _currentFilter == IssueSeverity.None 
            ? source 
            : source.Where(c => c.Severity == _currentFilter).ToList();

        // Filtro de NewTranslation vazio
        if (_filterEmptyTranslation)
        {
            filtered = filtered.Where(e => string.IsNullOrWhiteSpace(e.NewTranslation)).ToList();
        }

        // Aplicar busca se houver texto
        if (!string.IsNullOrWhiteSpace(txtSearch.Text))
        {
            var searchTerm = txtSearch.Text.ToLower();
            filtered = filtered.Where(e => 
                e.MsgId.ToLower().Contains(searchTerm) ||
                e.OriginalMsgStr.ToLower().Contains(searchTerm) ||
                (e.SuggestedMsgStr?.ToLower().Contains(searchTerm) ?? false) ||
                (e.NewTranslation?.ToLower().Contains(searchTerm) ?? false) ||
                (e.Reason?.ToLower().Contains(searchTerm) ?? false)
            ).ToList();
        }

        foreach (var entry in filtered)
        {
            _resultsBinding.Add(entry);
        }

        UpdateStatistics();
        
        var filterName = _filterEmptyTranslation 
            ? "Sem tradução (NewTranslation vazio)" 
            : (_showAllEntries ? "Todas as entradas" : GetFilterName(_currentFilter));
        
        Log($"Filtro aplicado: {filterName} ({filtered.Count} entradas)");
    }

    private void TxtSearch_TextChanged(object? sender, EventArgs e)
    {
        RefreshGrid();
    }

    private void GridResults_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
    {
        // Ordenação automática ao clicar no cabeçalho
        var column = gridResults.Columns[e.ColumnIndex];
        var direction = column.HeaderCell.SortGlyphDirection == SortOrder.Ascending 
            ? SortOrder.Descending 
            : SortOrder.Ascending;

        var propertyName = column.DataPropertyName;
        if (string.IsNullOrEmpty(propertyName))
            return;

        var sorted = direction == SortOrder.Ascending
            ? _resultsBinding.OrderBy(x => GetPropertyValue(x, propertyName)).ToList()
            : _resultsBinding.OrderByDescending(x => GetPropertyValue(x, propertyName)).ToList();

        _resultsBinding.Clear();
        foreach (var item in sorted)
        {
            _resultsBinding.Add(item);
        }

        column.HeaderCell.SortGlyphDirection = direction;
    }

    private object? GetPropertyValue(object obj, string propertyName)
    {
        return obj.GetType().GetProperty(propertyName)?.GetValue(obj, null);
    }

    private string GetFilterName(IssueSeverity severity)
    {
        return severity switch
        {
            IssueSeverity.Critical => "🔴 Críticos",
            IssueSeverity.High => "🟠 Altos",
            IssueSeverity.Medium => "🟡 Médios",
            IssueSeverity.Low => "🟢 Baixos",
            _ => "📋 Todos Problemas"
        };
    }

    private void UpdateStatistics()
    {
        var critical = _allCandidates.Count(c => c.Severity == IssueSeverity.Critical);
        var high = _allCandidates.Count(c => c.Severity == IssueSeverity.High);
        var medium = _allCandidates.Count(c => c.Severity == IssueSeverity.Medium);
        var low = _allCandidates.Count(c => c.Severity == IssueSeverity.Low);
        var marked = _resultsBinding.Count(e => e.ApplyFix);

        lblStats.Text = $"Total: {_allCandidates.Count} | 🔴 {critical} | 🟠 {high} | 🟡 {medium} | ✓ Marcados: {marked}";
        
        UpdateCostEstimate();
    }

    private void UpdateCostEstimate()
    {
        var markedCount = _resultsBinding.Count(e => e.ApplyFix);
        
        if (markedCount == 0)
        {
            lblCostEstimate.Text = "💰 Custo estimado: $0.00";
            return;
        }

        // Estimativa baseada no modelo
        // Gemini Flash 8B: $0.0375/M input, $0.15/M output
        // Média: ~50 tokens input + ~30 tokens output por entrada
        var avgInputTokens = 50;
        var avgOutputTokens = 30;
        
        var totalInputTokens = markedCount * avgInputTokens;
        var totalOutputTokens = markedCount * avgOutputTokens;
        
        var inputCost = (totalInputTokens / 1_000_000.0) * 0.0375;
        var outputCost = (totalOutputTokens / 1_000_000.0) * 0.15;
        var totalCost = inputCost + outputCost;

        lblCostEstimate.Text = $"💰 Custo estimado: ${totalCost:F4} ({markedCount} entradas)";
    }

    private void BtnBrowseInput_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog { Filter = "PO Files (*.po)|*.po|All Files (*.*)|*.*" };
        if (dialog.ShowDialog() == DialogResult.OK)
        {
            txtInputFile.Text = dialog.FileName;
            if (string.IsNullOrWhiteSpace(txtOutputFile.Text))
            {
                var dir = Path.GetDirectoryName(dialog.FileName);
                var filename = Path.GetFileNameWithoutExtension(dialog.FileName);
                txtOutputFile.Text = Path.Combine(dir ?? "", $"{filename}_fixed.po");
            }
        }
    }

    private void BtnBrowseOutput_Click(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog { Filter = "PO Files (*.po)|*.po|All Files (*.*)|*.*" };
        if (dialog.ShowDialog() == DialogResult.OK)
        {
            txtOutputFile.Text = dialog.FileName;
        }
    }

    private async void BtnAnalyze_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtInputFile.Text) || !File.Exists(txtInputFile.Text))
        {
            MessageBox.Show("Selecione um arquivo .po válido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        if (string.IsNullOrWhiteSpace(_apiKey))
        {
            MessageBox.Show("Configure o OpenRouter primeiro (botão ⚙ Configurar).", "Configuração Necessária", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _resultsBinding.Clear();
        txtLog.Clear();
        progressBar.Value = 0;

        Log("Carregando arquivo .po...");
        
        if (!await _poLoader.LoadAsync(txtInputFile.Text))
        {
            MessageBox.Show("Erro ao carregar arquivo .po.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Log($"Carregado: {_poLoader.Entries.Count} entradas");

        _cancellationTokenSource = new CancellationTokenSource();
        SetUIState(analyzing: true);

        try
        {
            Log($"Analisando {_poLoader.Entries.Count} entradas...");
            
            // Fase 1: Validações instantâneas
            Log("Fase 1: Validações rápidas (placeholders, vazios)...");
            var candidates = PreFilterLocal(_poLoader.Entries);
            Log($"Validações rápidas: {candidates.Count} problemas encontrados");

            // Fase 2: LibreTranslate em lotes (se habilitado)
            if (_useLibre && !string.IsNullOrWhiteSpace(_libreUrl))
            {
                Log("Fase 2: Triagem com LibreTranslate em lotes...");
                var toCheck = _poLoader.Entries.Where(e => !candidates.Contains(e) && e.MsgId.Trim().Length > 3).ToList();
                
                if (toCheck.Count > 0)
                {
                    var libCandidates = await LibreTranslateTriageInBatches(toCheck, _cancellationTokenSource.Token);
                    candidates.AddRange(libCandidates);
                    Log($"LibreTranslate: +{libCandidates.Count} problemas adicionais");
                }
            }

            // Salvar todos candidatos
            _allCandidates = candidates;
            
            // Contar por severidade
            var critical = candidates.Count(c => c.Severity == IssueSeverity.Critical);
            var high = candidates.Count(c => c.Severity == IssueSeverity.High);
            var medium = candidates.Count(c => c.Severity == IssueSeverity.Medium);
            var low = candidates.Count(c => c.Severity == IssueSeverity.Low);

            Log($"Análise concluída: 🔴 {critical} críticos | 🟠 {high} altos | 🟡 {medium} médios | 🟢 {low} baixos");
            
            // Aplicar filtro inicial (mostrar só problemáticos)
            _showAllEntries = false;
            RefreshGrid();
            
            lblProgressLabel.Text = $"Análise concluída";
            lblStatus.Text = $"✓ {candidates.Count} problemas de {_poLoader.Entries.Count} entradas. Use filtros e marque para executar.";

            if (candidates.Count > 0)
            {
                btnExecute.Enabled = true;
            }
            else
            {
                MessageBox.Show("Nenhum problema encontrado!\n\nTodas as traduções parecem estar corretas.", "Análise Concluída", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (OperationCanceledException)
        {
            Log("Análise cancelada.");
            lblProgressLabel.Text = "Cancelado pelo usuário";
            lblStatus.Text = "⚠ Análise cancelada";
        }
        catch (Exception ex)
        {
            Log($"Erro: {ex.Message}");
            lblProgressLabel.Text = "Erro na análise";
            lblStatus.Text = $"❌ Erro: {ex.Message}";
            MessageBox.Show($"Erro durante análise: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetUIState(analyzing: false);
        }
    }

    private void BtnCancel_Click(object? sender, EventArgs e)
    {
        _cancellationTokenSource?.Cancel();
        btnCancel.Enabled = false;
    }

    private async void BtnSave_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtOutputFile.Text))
        {
            MessageBox.Show("Informe o arquivo de saída.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        var toApply = _resultsBinding.Where(e => e.ApplyFix).ToList();
        
        if (toApply.Count == 0)
        {
            MessageBox.Show("Nenhuma alteração marcada para aplicar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Log($"Salvando {toApply.Count} alterações...");

        try
        {
            if (await _poLoader.SaveAsync(txtOutputFile.Text, toApply))
            {
                Log($"Arquivo salvo: {txtOutputFile.Text}");
                MessageBox.Show($"Arquivo salvo com sucesso!\n{toApply.Count} alterações aplicadas.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Erro ao salvar arquivo.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        catch (Exception ex)
        {
            Log($"Erro ao salvar: {ex.Message}");
            MessageBox.Show($"Erro: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void GridResults_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        var entry = _resultsBinding[e.RowIndex];
        
        using var editForm = new EditEntryForm(entry);
        if (editForm.ShowDialog() == DialogResult.OK)
        {
            gridResults.Refresh();
            UpdateStatistics();
            Log($"Entrada linha {entry.LineNumber} editada manualmente.");
        }
    }
    
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _cancellationTokenSource?.Cancel();
        base.OnFormClosing(e);
    }

    private void SetUIState(bool analyzing)
    {
        btnAnalyze.Enabled = !analyzing;
        btnCancel.Enabled = analyzing;
        btnBrowseInput.Enabled = !analyzing;
        btnBrowseOutput.Enabled = !analyzing;
        
        if (!analyzing)
        {
            progressBar.Value = 0;
            lblProgressLabel.Text = "Aguardando...";
        }
    }

    private void Log(string message)
    {
        if (InvokeRequired)
        {
            Invoke(() => Log(message));
            return;
        }

        txtLog.AppendText(message + Environment.NewLine);
    }

    private void UpdateProgress(int current, int total)
    {
        if (InvokeRequired)
        {
            Invoke(() => UpdateProgress(current, total));
            return;
        }

        if (total > 0)
        {
            progressBar.Maximum = total;
            progressBar.Value = Math.Min(current, total);
            int percentage = (int)((double)current / total * 100);
            lblProgressLabel.Text = $"Processando: {current} de {total} ({percentage}%)";
            lblStatus.Text = $"⏳ Em progresso... {current}/{total}";
        }
    }
}

