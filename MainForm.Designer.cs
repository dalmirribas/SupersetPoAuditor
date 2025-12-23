using SupersetPoAuditor.Models;

namespace SupersetPoAuditor;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;
    private GroupBox grpFiles;
    private GroupBox grpActions;
    private GroupBox grpProgress;
    private GroupBox grpResults;
    private GroupBox grpLog;
    private TextBox txtInputFile;
    private Button btnBrowseInput;
    private TextBox txtOutputFile;
    private Button btnBrowseOutput;
    private CheckBox chkDryRun;
    private Button btnConfig;
    private Button btnAnalyze;
    private Button btnExecute;
    private Button btnCancel;
    private Button btnSave;
    private Button btnSelectAll;
    private Button btnSelectNone;
    private Button btnFilterCritical;
    private Button btnFilterHigh;
    private Button btnFilterMedium;
    private Button btnFilterAll;
    private Button btnShowAll;
    private TextBox txtSearch;
    private Label lblSearch;
    private Label lblStats;
    private Label lblCostEstimate;
    private ProgressBar progressBar;
    private Label lblStatus;
    private DataGridView gridResults;
    private TextBox txtLog;
    private Label lblInputFile;
    private Label lblOutputFile;
    private Label lblProgressLabel;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.grpFiles = new GroupBox();
        this.lblInputFile = new Label();
        this.txtInputFile = new TextBox();
        this.btnBrowseInput = new Button();
        this.lblOutputFile = new Label();
        this.txtOutputFile = new TextBox();
        this.btnBrowseOutput = new Button();
        this.grpActions = new GroupBox();
        this.chkDryRun = new CheckBox();
        this.btnConfig = new Button();
        this.btnAnalyze = new Button();
        this.btnExecute = new Button();
        this.btnCancel = new Button();
        this.btnSave = new Button();
        this.grpProgress = new GroupBox();
        this.lblProgressLabel = new Label();
        this.progressBar = new ProgressBar();
        this.lblStatus = new Label();
        this.grpResults = new GroupBox();
        this.btnSelectAll = new Button();
        this.btnSelectNone = new Button();
        this.btnFilterCritical = new Button();
        this.btnFilterHigh = new Button();
        this.btnFilterMedium = new Button();
        this.btnFilterAll = new Button();
        this.btnShowAll = new Button();
        this.txtSearch = new TextBox();
        this.lblSearch = new Label();
        this.lblStats = new Label();
        this.lblCostEstimate = new Label();
        this.gridResults = new DataGridView();
        this.grpLog = new GroupBox();
        this.txtLog = new TextBox();
        this.grpFiles.SuspendLayout();
        this.grpActions.SuspendLayout();
        this.grpProgress.SuspendLayout();
        this.grpResults.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.gridResults)).BeginInit();
        this.grpLog.SuspendLayout();
        this.SuspendLayout();

        // GroupBox Arquivos
        this.grpFiles.Location = new Point(10, 10);
        this.grpFiles.Size = new Size(1560, 110);
        this.grpFiles.Text = "📁 Arquivos";
        this.grpFiles.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        this.lblInputFile.Location = new Point(15, 30);
        this.lblInputFile.Size = new Size(90, 23);
        this.lblInputFile.Text = "Entrada:";
        this.lblInputFile.TextAlign = ContentAlignment.MiddleRight;

        this.txtInputFile.Location = new Point(115, 30);
        this.txtInputFile.Size = new Size(1290, 27);
        this.txtInputFile.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        this.btnBrowseInput.Location = new Point(1415, 29);
        this.btnBrowseInput.Size = new Size(130, 29);
        this.btnBrowseInput.Text = "📂 Procurar...";
        this.btnBrowseInput.UseVisualStyleBackColor = true;
        this.btnBrowseInput.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this.btnBrowseInput.Click += BtnBrowseInput_Click;

        this.lblOutputFile.Location = new Point(15, 70);
        this.lblOutputFile.Size = new Size(90, 23);
        this.lblOutputFile.Text = "Saída:";
        this.lblOutputFile.TextAlign = ContentAlignment.MiddleRight;

        this.txtOutputFile.Location = new Point(115, 70);
        this.txtOutputFile.Size = new Size(1290, 27);
        this.txtOutputFile.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        this.btnBrowseOutput.Location = new Point(1415, 69);
        this.btnBrowseOutput.Size = new Size(130, 29);
        this.btnBrowseOutput.Text = "📂 Procurar...";
        this.btnBrowseOutput.UseVisualStyleBackColor = true;
        this.btnBrowseOutput.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this.btnBrowseOutput.Click += BtnBrowseOutput_Click;

        this.grpFiles.Controls.Add(this.lblInputFile);
        this.grpFiles.Controls.Add(this.txtInputFile);
        this.grpFiles.Controls.Add(this.btnBrowseInput);
        this.grpFiles.Controls.Add(this.lblOutputFile);
        this.grpFiles.Controls.Add(this.txtOutputFile);
        this.grpFiles.Controls.Add(this.btnBrowseOutput);

        // GroupBox Ações
        this.grpActions.Location = new Point(10, 130);
        this.grpActions.Size = new Size(1560, 85);
        this.grpActions.Text = "▶ Ações";
        this.grpActions.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        this.chkDryRun.Location = new Point(15, 25);
        this.chkDryRun.Size = new Size(400, 24);
        this.chkDryRun.Text = "🔍 Dry-run (não salvar arquivo)";

        this.btnConfig.Location = new Point(15, 50);
        this.btnConfig.Size = new Size(130, 30);
        this.btnConfig.Text = "⚙ Configurar";
        this.btnConfig.UseVisualStyleBackColor = true;
        this.btnConfig.Click += BtnConfig_Click;

        this.btnAnalyze.Location = new Point(155, 50);
        this.btnAnalyze.Size = new Size(170, 30);
        this.btnAnalyze.Text = "🔍 Analisar (Triagem)";
        this.btnAnalyze.UseVisualStyleBackColor = true;
        this.btnAnalyze.Click += BtnAnalyze_Click;

        this.btnExecute.Location = new Point(335, 50);
        this.btnExecute.Size = new Size(170, 30);
        this.btnExecute.Text = "▶ Executar (LLM)";
        this.btnExecute.UseVisualStyleBackColor = true;
        this.btnExecute.Enabled = false;
        this.btnExecute.Font = new Font(this.btnExecute.Font.FontFamily, 10, FontStyle.Bold);
        this.btnExecute.Click += BtnExecute_Click;

        this.btnCancel.Location = new Point(515, 50);
        this.btnCancel.Size = new Size(130, 30);
        this.btnCancel.Text = "⏹ Cancelar";
        this.btnCancel.Enabled = false;
        this.btnCancel.UseVisualStyleBackColor = true;
        this.btnCancel.Click += BtnCancel_Click;

        this.btnSave.Location = new Point(655, 50);
        this.btnSave.Size = new Size(130, 30);
        this.btnSave.Text = "💾 Salvar";
        this.btnSave.Enabled = false;
        this.btnSave.UseVisualStyleBackColor = true;
        this.btnSave.Font = new Font(this.btnSave.Font.FontFamily, 10, FontStyle.Bold);
        this.btnSave.Click += BtnSave_Click;

        this.grpActions.Controls.Add(this.chkDryRun);
        this.grpActions.Controls.Add(this.btnConfig);
        this.grpActions.Controls.Add(this.btnAnalyze);
        this.grpActions.Controls.Add(this.btnExecute);
        this.grpActions.Controls.Add(this.btnCancel);
        this.grpActions.Controls.Add(this.btnSave);

        // GroupBox Progresso
        this.grpProgress.Location = new Point(10, 225);
        this.grpProgress.Size = new Size(1560, 95);
        this.grpProgress.Text = "📊 Progresso";
        this.grpProgress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        this.lblProgressLabel.Location = new Point(15, 25);
        this.lblProgressLabel.Size = new Size(1530, 20);
        this.lblProgressLabel.Text = "Aguardando...";
        this.lblProgressLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        this.progressBar.Location = new Point(15, 50);
        this.progressBar.Size = new Size(1530, 25);
        this.progressBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        this.lblStatus.Location = new Point(15, 78);
        this.lblStatus.Size = new Size(1530, 20);
        this.lblStatus.Text = "💡 1) Analisar = triagem local  |  2) Marcar linhas  |  3) Executar = traduzir com LLM  |  4) Salvar";
        this.lblStatus.Font = new Font(this.lblStatus.Font, FontStyle.Italic);
        this.lblStatus.ForeColor = Color.DarkBlue;
        this.lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        this.grpProgress.Controls.Add(this.lblProgressLabel);
        this.grpProgress.Controls.Add(this.progressBar);
        this.grpProgress.Controls.Add(this.lblStatus);

        // GroupBox Resultados
        this.grpResults.Location = new Point(10, 330);
        this.grpResults.Size = new Size(1560, 340);
        this.grpResults.Text = "📋 Traduções (duplo-clique para editar)";
        this.grpResults.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        // Linha 1: Ações e Filtros
        this.btnSelectAll.Location = new Point(15, 25);
        this.btnSelectAll.Size = new Size(110, 28);
        this.btnSelectAll.Text = "✓ Marcar";
        this.btnSelectAll.UseVisualStyleBackColor = true;
        this.btnSelectAll.Click += BtnSelectAll_Click;

        this.btnSelectNone.Location = new Point(130, 25);
        this.btnSelectNone.Size = new Size(110, 28);
        this.btnSelectNone.Text = "✗ Desmarcar";
        this.btnSelectNone.UseVisualStyleBackColor = true;
        this.btnSelectNone.Click += BtnSelectNone_Click;

        // Filtros de severidade
        this.btnFilterCritical.Location = new Point(260, 25);
        this.btnFilterCritical.Size = new Size(95, 28);
        this.btnFilterCritical.Text = "🔴 Críticos";
        this.btnFilterCritical.UseVisualStyleBackColor = true;
        this.btnFilterCritical.Click += (s, e) => ApplyFilter(IssueSeverity.Critical);

        this.btnFilterHigh.Location = new Point(360, 25);
        this.btnFilterHigh.Size = new Size(75, 28);
        this.btnFilterHigh.Text = "🟠 Altos";
        this.btnFilterHigh.UseVisualStyleBackColor = true;
        this.btnFilterHigh.Click += (s, e) => ApplyFilter(IssueSeverity.High);

        this.btnFilterMedium.Location = new Point(440, 25);
        this.btnFilterMedium.Size = new Size(85, 28);
        this.btnFilterMedium.Text = "🟡 Médios";
        this.btnFilterMedium.UseVisualStyleBackColor = true;
        this.btnFilterMedium.Click += (s, e) => ApplyFilter(IssueSeverity.Medium);

        this.btnFilterAll.Location = new Point(530, 25);
        this.btnFilterAll.Size = new Size(90, 28);
        this.btnFilterAll.Text = "⚠ Problemas";
        this.btnFilterAll.UseVisualStyleBackColor = true;
        this.btnFilterAll.Click += (s, e) => ApplyFilter(IssueSeverity.None);

        this.btnShowAll.Location = new Point(625, 25);
        this.btnShowAll.Size = new Size(90, 28);
        this.btnShowAll.Text = "📋 Todas";
        this.btnShowAll.UseVisualStyleBackColor = true;
        this.btnShowAll.Click += BtnShowAll_Click;

        var btnApplySuggestions = new Button
        {
            Location = new Point(730, 25),
            Size = new Size(140, 28),
            Text = "⬇ Aplicar Sugestões",
            UseVisualStyleBackColor = true
        };
        btnApplySuggestions.Click += BtnApplySuggestions_Click;

        var btnFilterEmpty = new Button
        {
            Location = new Point(880, 25),
            Size = new Size(120, 28),
            Text = "⚪ Sem Tradução",
            UseVisualStyleBackColor = true
        };
        btnFilterEmpty.Click += (s, e) => ApplyEmptyFilter();

        // Busca
        this.lblSearch.Location = new Point(1010, 25);
        this.lblSearch.Size = new Size(50, 28);
        this.lblSearch.Text = "🔍";
        this.lblSearch.TextAlign = ContentAlignment.MiddleCenter;

        this.txtSearch.Location = new Point(1065, 25);
        this.txtSearch.Size = new Size(200, 28);
        this.txtSearch.PlaceholderText = "Buscar...";
        this.txtSearch.TextChanged += TxtSearch_TextChanged;

        // Estatísticas (linha 2)
        this.lblStats.Location = new Point(15, 58);
        this.lblStats.Size = new Size(600, 22);
        this.lblStats.Text = "Total: 0 | 🔴 0 | 🟠 0 | 🟡 0 | ✓ Marcados: 0";
        this.lblStats.TextAlign = ContentAlignment.MiddleLeft;
        this.lblStats.Font = new Font(this.Font.FontFamily, 8.5f, FontStyle.Bold);
        this.lblStats.Anchor = AnchorStyles.Top | AnchorStyles.Left;

        // Estimativa de custo
        this.lblCostEstimate.Location = new Point(620, 58);
        this.lblCostEstimate.Size = new Size(920, 22);
        this.lblCostEstimate.Text = "💰 Custo estimado: $0.00";
        this.lblCostEstimate.TextAlign = ContentAlignment.MiddleRight;
        this.lblCostEstimate.ForeColor = Color.DarkGreen;
        this.lblCostEstimate.Font = new Font(this.Font.FontFamily, 8.5f, FontStyle.Bold);
        this.lblCostEstimate.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        this.gridResults.Location = new Point(15, 85);
        this.gridResults.Size = new Size(1530, 240);
        this.gridResults.AllowUserToAddRows = false;
        this.gridResults.AllowUserToDeleteRows = false;
        this.gridResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        this.gridResults.MultiSelect = true;
        this.gridResults.RowHeadersWidth = 30;
        this.gridResults.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        this.gridResults.CellDoubleClick += GridResults_CellDoubleClick;
        this.gridResults.ColumnHeaderMouseClick += GridResults_ColumnHeaderMouseClick;

        this.grpResults.Controls.Add(this.btnSelectAll);
        this.grpResults.Controls.Add(this.btnSelectNone);
        this.grpResults.Controls.Add(this.btnFilterCritical);
        this.grpResults.Controls.Add(this.btnFilterHigh);
        this.grpResults.Controls.Add(this.btnFilterMedium);
        this.grpResults.Controls.Add(this.btnFilterAll);
        this.grpResults.Controls.Add(this.btnShowAll);
        this.grpResults.Controls.Add(btnApplySuggestions);
        this.grpResults.Controls.Add(btnFilterEmpty);
        this.grpResults.Controls.Add(this.lblSearch);
        this.grpResults.Controls.Add(this.txtSearch);
        this.grpResults.Controls.Add(this.lblStats);
        this.grpResults.Controls.Add(this.lblCostEstimate);
        this.grpResults.Controls.Add(this.gridResults);

        // GroupBox Log (rodapé)
        this.grpLog.Location = new Point(10, 680);
        this.grpLog.Size = new Size(1560, 200);
        this.grpLog.Text = "📝 Log de Execução";
        this.grpLog.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        this.txtLog.Dock = DockStyle.Fill;
        this.txtLog.Multiline = true;
        this.txtLog.ReadOnly = true;
        this.txtLog.ScrollBars = ScrollBars.Vertical;
        this.txtLog.Font = new Font("Consolas", 9);
        this.txtLog.BackColor = Color.FromArgb(240, 240, 240);

        this.grpLog.Controls.Add(this.txtLog);

        // MainForm
        this.AutoScaleDimensions = new SizeF(8F, 19F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(1580, 890);
        this.Controls.Add(this.grpFiles);
        this.Controls.Add(this.grpActions);
        this.Controls.Add(this.grpProgress);
        this.Controls.Add(this.grpResults);
        this.Controls.Add(this.grpLog);
        this.MinimumSize = new Size(1200, 700);
        this.Name = "MainForm";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Superset PO Auditor v1.4";
        this.Load += MainForm_Load;
        this.grpFiles.ResumeLayout(false);
        this.grpFiles.PerformLayout();
        this.grpActions.ResumeLayout(false);
        this.grpActions.PerformLayout();
        this.grpProgress.ResumeLayout(false);
        this.grpProgress.PerformLayout();
        this.grpResults.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.gridResults)).EndInit();
        this.grpLog.ResumeLayout(false);
        this.grpLog.PerformLayout();
        this.ResumeLayout(false);
    }
}
