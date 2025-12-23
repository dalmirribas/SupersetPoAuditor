using System.Text.Json;

namespace SupersetPoAuditor;

public partial class ConfigForm : Form
{
    private const string ConfigFile = "config.json";

    public string ApiKey => txtApiKey.Text;
    public string Model => txtModel.Text;
    public string LibreUrl => txtLibreUrl.Text;
    public bool UseLibre => chkUseLibre.Checked;
    public decimal SimilarityThreshold => numSimilarityThreshold.Value;

    private TextBox txtApiKey = null!;
    private TextBox txtModel = null!;
    private TextBox txtPrompt = null!;
    private NumericUpDown numBatchSize = null!;
    private TextBox txtLibreUrl = null!;
    private CheckBox chkUseLibre = null!;
    private NumericUpDown numSimilarityThreshold = null!;
    private Button btnSave = null!;
    private Button btnCancel = null!;
    private GroupBox grpOpenRouter = null!;
    private GroupBox grpLibreTranslate = null!;
    private Label lblApiKey = null!;
    private Label lblModel = null!;
    private Label lblPrompt = null!;
    private Label lblBatchSize = null!;
    private Label lblLibreUrl = null!;
    private Label lblBatchInfo;
    private Label lblSimilarity = null!;

    public ConfigForm()
    {
        InitializeComponent();
        LoadConfig();
    }

    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConfigForm));
        grpOpenRouter = new GroupBox();
        lblApiKey = new Label();
        txtApiKey = new TextBox();
        lblModel = new Label();
        txtModel = new TextBox();
        lblPrompt = new Label();
        txtPrompt = new TextBox();
        lblBatchSize = new Label();
        numBatchSize = new NumericUpDown();
        lblBatchInfo = new Label();
        grpLibreTranslate = new GroupBox();
        chkUseLibre = new CheckBox();
        lblLibreUrl = new Label();
        txtLibreUrl = new TextBox();
        lblSimilarity = new Label();
        numSimilarityThreshold = new NumericUpDown();
        btnSave = new Button();
        btnCancel = new Button();
        grpOpenRouter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numBatchSize).BeginInit();
        grpLibreTranslate.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numSimilarityThreshold).BeginInit();
        SuspendLayout();
        // 
        // grpOpenRouter
        // 
        grpOpenRouter.Controls.Add(lblApiKey);
        grpOpenRouter.Controls.Add(txtApiKey);
        grpOpenRouter.Controls.Add(lblModel);
        grpOpenRouter.Controls.Add(txtModel);
        grpOpenRouter.Controls.Add(lblPrompt);
        grpOpenRouter.Controls.Add(txtPrompt);
        grpOpenRouter.Controls.Add(lblBatchSize);
        grpOpenRouter.Controls.Add(numBatchSize);
        grpOpenRouter.Controls.Add(lblBatchInfo);
        grpOpenRouter.Location = new Point(15, 15);
        grpOpenRouter.Name = "grpOpenRouter";
        grpOpenRouter.Size = new Size(560, 240);
        grpOpenRouter.TabIndex = 0;
        grpOpenRouter.TabStop = false;
        grpOpenRouter.Text = "🤖 OpenRouter (Obrigatório)";
        // 
        // lblApiKey
        // 
        lblApiKey.Location = new Point(15, 30);
        lblApiKey.Name = "lblApiKey";
        lblApiKey.Size = new Size(100, 23);
        lblApiKey.TabIndex = 0;
        lblApiKey.Text = "API Key:";
        lblApiKey.TextAlign = ContentAlignment.MiddleRight;
        // 
        // txtApiKey
        // 
        txtApiKey.Location = new Point(125, 30);
        txtApiKey.Name = "txtApiKey";
        txtApiKey.PasswordChar = '●';
        txtApiKey.Size = new Size(410, 23);
        txtApiKey.TabIndex = 1;
        // 
        // lblModel
        // 
        lblModel.Location = new Point(15, 70);
        lblModel.Name = "lblModel";
        lblModel.Size = new Size(100, 23);
        lblModel.TabIndex = 2;
        lblModel.Text = "Modelo LLM:";
        lblModel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // txtModel
        // 
        txtModel.Location = new Point(125, 70);
        txtModel.Name = "txtModel";
        txtModel.Size = new Size(410, 23);
        txtModel.TabIndex = 3;
        txtModel.Text = "google/gemini-2.0-flash-exp";
        // 
        // lblPrompt
        // 
        lblPrompt.Location = new Point(15, 110);
        lblPrompt.Name = "lblPrompt";
        lblPrompt.Size = new Size(100, 23);
        lblPrompt.TabIndex = 4;
        lblPrompt.Text = "Prompt:";
        lblPrompt.TextAlign = ContentAlignment.TopRight;
        // 
        // txtPrompt
        // 
        txtPrompt.Font = new Font("Consolas", 9F);
        txtPrompt.Location = new Point(125, 110);
        txtPrompt.Multiline = true;
        txtPrompt.Name = "txtPrompt";
        txtPrompt.ScrollBars = ScrollBars.Vertical;
        txtPrompt.Size = new Size(410, 80);
        txtPrompt.TabIndex = 5;
        txtPrompt.Text = resources.GetString("txtPrompt.Text");
        // 
        // lblBatchSize
        // 
        lblBatchSize.Location = new Point(15, 200);
        lblBatchSize.Name = "lblBatchSize";
        lblBatchSize.Size = new Size(100, 23);
        lblBatchSize.TabIndex = 6;
        lblBatchSize.Text = "Lote (LLM):";
        lblBatchSize.TextAlign = ContentAlignment.MiddleRight;
        // 
        // numBatchSize
        // 
        numBatchSize.Location = new Point(125, 200);
        numBatchSize.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
        numBatchSize.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numBatchSize.Name = "numBatchSize";
        numBatchSize.Size = new Size(100, 23);
        numBatchSize.TabIndex = 7;
        numBatchSize.Value = new decimal(new int[] { 1, 0, 0, 0 });
        // 
        // lblBatchInfo
        // 
        lblBatchInfo.Location = new Point(0, 19);
        lblBatchInfo.Name = "lblBatchInfo";
        lblBatchInfo.Size = new Size(100, 23);
        lblBatchInfo.TabIndex = 8;
        // 
        // grpLibreTranslate
        // 
        grpLibreTranslate.Controls.Add(chkUseLibre);
        grpLibreTranslate.Controls.Add(lblLibreUrl);
        grpLibreTranslate.Controls.Add(txtLibreUrl);
        grpLibreTranslate.Controls.Add(lblSimilarity);
        grpLibreTranslate.Controls.Add(numSimilarityThreshold);
        grpLibreTranslate.Location = new Point(15, 270);
        grpLibreTranslate.Name = "grpLibreTranslate";
        grpLibreTranslate.Size = new Size(560, 120);
        grpLibreTranslate.TabIndex = 1;
        grpLibreTranslate.TabStop = false;
        grpLibreTranslate.Text = "🌐 LibreTranslate (Opcional)";
        // 
        // chkUseLibre
        // 
        chkUseLibre.Location = new Point(125, 30);
        chkUseLibre.Name = "chkUseLibre";
        chkUseLibre.Size = new Size(410, 24);
        chkUseLibre.TabIndex = 0;
        chkUseLibre.Text = "✓ Usar LibreTranslate para triagem";
        // 
        // lblLibreUrl
        // 
        lblLibreUrl.Location = new Point(15, 65);
        lblLibreUrl.Name = "lblLibreUrl";
        lblLibreUrl.Size = new Size(100, 23);
        lblLibreUrl.TabIndex = 1;
        lblLibreUrl.Text = "URL:";
        lblLibreUrl.TextAlign = ContentAlignment.MiddleRight;
        // 
        // txtLibreUrl
        // 
        txtLibreUrl.Location = new Point(125, 65);
        txtLibreUrl.Name = "txtLibreUrl";
        txtLibreUrl.Size = new Size(280, 23);
        txtLibreUrl.TabIndex = 2;
        txtLibreUrl.Text = "http://localhost:5000";
        // 
        // lblSimilarity
        // 
        lblSimilarity.Location = new Point(410, 65);
        lblSimilarity.Name = "lblSimilarity";
        lblSimilarity.Size = new Size(60, 23);
        lblSimilarity.TabIndex = 3;
        lblSimilarity.Text = "Limite:";
        lblSimilarity.TextAlign = ContentAlignment.MiddleRight;
        // 
        // numSimilarityThreshold
        // 
        numSimilarityThreshold.DecimalPlaces = 2;
        numSimilarityThreshold.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
        numSimilarityThreshold.Location = new Point(475, 65);
        numSimilarityThreshold.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
        numSimilarityThreshold.Name = "numSimilarityThreshold";
        numSimilarityThreshold.Size = new Size(60, 23);
        numSimilarityThreshold.TabIndex = 4;
        numSimilarityThreshold.Value = new decimal(new int[] { 55, 0, 0, 131072 });
        // 
        // btnSave
        // 
        btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnSave.Location = new Point(345, 410);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(100, 35);
        btnSave.TabIndex = 2;
        btnSave.Text = "💾 Salvar";
        btnSave.UseVisualStyleBackColor = true;
        btnSave.Click += BtnSave_Click;
        // 
        // btnCancel
        // 
        btnCancel.Location = new Point(455, 410);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(100, 35);
        btnCancel.TabIndex = 3;
        btnCancel.Text = "✖ Cancelar";
        btnCancel.UseVisualStyleBackColor = true;
        btnCancel.Click += btnCancel_Click;
        // 
        // ConfigForm
        // 
        ClientSize = new Size(580, 461);
        Controls.Add(grpOpenRouter);
        Controls.Add(grpLibreTranslate);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ConfigForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "⚙ Configurações";
        grpOpenRouter.ResumeLayout(false);
        grpOpenRouter.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numBatchSize).EndInit();
        grpLibreTranslate.ResumeLayout(false);
        grpLibreTranslate.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numSimilarityThreshold).EndInit();
        ResumeLayout(false);
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtApiKey.Text))
        {
            MessageBox.Show("Informe a API Key do OpenRouter.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtApiKey.Focus();
            return;
        }

        SaveConfig();
        this.DialogResult = DialogResult.OK;
    }

    private void LoadConfig()
    {
        try
        {
            if (File.Exists(ConfigFile))
            {
                var json = File.ReadAllText(ConfigFile);
                var config = JsonSerializer.Deserialize<ConfigData>(json);

                if (config != null)
                {
                    txtApiKey.Text = config.ApiKey ?? "";
                    txtModel.Text = config.Model ?? "google/gemini-2.0-flash-exp";
                    txtPrompt.Text = config.CustomPrompt ?? txtPrompt.Text;
                    numBatchSize.Value = Math.Max(1, Math.Min(20, config.BatchSize));
                    txtLibreUrl.Text = config.LibreUrl ?? "http://localhost:5000";
                    chkUseLibre.Checked = config.UseLibre;
                    numSimilarityThreshold.Value = config.SimilarityThreshold;
                }
            }
        }
        catch { }
    }

    private void SaveConfig()
    {
        try
        {
            var config = new ConfigData
            {
                ApiKey = txtApiKey.Text,
                Model = txtModel.Text,
                CustomPrompt = txtPrompt.Text,
                BatchSize = (int)numBatchSize.Value,
                LibreUrl = txtLibreUrl.Text,
                UseLibre = chkUseLibre.Checked,
                SimilarityThreshold = numSimilarityThreshold.Value
            };

            var json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(ConfigFile, json);
        }
        catch { }
    }

    private class ConfigData
    {
        public string? ApiKey { get; set; }
        public string? Model { get; set; }
        public string? CustomPrompt { get; set; }
        public int BatchSize { get; set; } = 1;
        public string? LibreUrl { get; set; }
        public bool UseLibre { get; set; }
        public decimal SimilarityThreshold { get; set; }
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
         this.DialogResult = DialogResult.Cancel;
    }
}

