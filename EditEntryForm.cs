using SupersetPoAuditor.Models;

namespace SupersetPoAuditor;

#pragma warning disable CS8618
public partial class EditEntryForm : Form
{
    private readonly TranslationEntry _entry;
    
    // Tabs
    private TabControl tabControl;
    private TabPage tabOriginal;
    private TabPage tabTranslations;
    private TabPage tabMetadata;
    
    // Tab Original
    private Label lblMsgId;
    private TextBox txtMsgId;
    private Label lblMsgIdPlural;
    private TextBox txtMsgIdPlural;
    private Label lblIsPlural;
    
    // Tab Translations
    private GroupBox grpOriginal;
    private Label lblOriginalMsgStr;
    private TextBox txtOriginalMsgStr;
    private Label lblOriginalPlurals;
    private TextBox txtOriginalPlurals;
    
    private GroupBox grpSuggestion;
    private Label lblSuggestedMsgStr;
    private TextBox txtSuggestedMsgStr;
    private Label lblSimilarity;
    
    private GroupBox grpNewTranslation;
    private Label lblNewTranslation;
    private TextBox txtNewTranslation;
    private Label lblNewPlurals;
    private TextBox txtNewPlurals;
    
    // Tab Metadata
    private Label lblLineNumber;
    private Label lblKey;
    private Label lblSeverity;
    private Label lblReason;
    private TextBox txtReason;
    private Label lblComments;
    private TextBox txtComments;
    private Label lblExtractedComments;
    private TextBox txtExtractedComments;
    private CheckBox chkShouldFix;
    private CheckBox chkApplyFix;
    
    // Buttons
    private Button btnSave;
    private Button btnCancel;

    public EditEntryForm(TranslationEntry entry)
    {
        _entry = entry;
        InitializeComponent();
        LoadData();
    }

    private void InitializeComponent()
    {
        // Tab control
        tabControl = new TabControl();
        tabOriginal = new TabPage("📝 Original");
        tabTranslations = new TabPage("🌐 Traduções");
        tabMetadata = new TabPage("ℹ️ Metadados");
        
        // Buttons
        btnSave = new Button();
        btnCancel = new Button();
        
        SuspendLayout();
        
        // ===== TAB CONTROL =====
        tabControl.Location = new Point(10, 10);
        tabControl.Size = new Size(980, 590);
        tabControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        tabControl.Controls.Add(tabOriginal);
        tabControl.Controls.Add(tabTranslations);
        tabControl.Controls.Add(tabMetadata);
        
        // ===== TAB ORIGINAL =====
        InitializeTabOriginal();
        
        // ===== TAB TRANSLATIONS =====
        InitializeTabTranslations();
        
        // ===== TAB METADATA =====
        InitializeTabMetadata();
        
        // ===== BUTTONS =====
        btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnSave.Location = new Point(780, 610);
        btnSave.Size = new Size(100, 35);
        btnSave.Text = "💾 Salvar";
        btnSave.UseVisualStyleBackColor = true;
        btnSave.Click += BtnSave_Click;
        
        btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnCancel.Location = new Point(890, 610);
        btnCancel.Size = new Size(100, 35);
        btnCancel.Text = "✖ Cancelar";
        btnCancel.UseVisualStyleBackColor = true;
        btnCancel.Click += btnCancel_Click;
        
        // ===== FORM =====
        ClientSize = new Size(1000, 660);
        Controls.Add(tabControl);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        MinimizeBox = false;
        MinimumSize = new Size(800, 600);
        Name = "EditEntryForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "✏️ Editar Entrada de Tradução";
        ResumeLayout(false);
    }

    private void InitializeTabOriginal()
    {
        // msgid
        lblMsgId = new Label
        {
            Location = new Point(15, 15),
            Size = new Size(400, 23),
            Text = "📌 msgid (texto original em inglês):",
            Font = new Font("Segoe UI", 9F, FontStyle.Bold)
        };
        
        txtMsgId = new TextBox
        {
            Location = new Point(15, 43),
            Size = new Size(930, 120),
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            ReadOnly = true,
            BackColor = Color.FromArgb(250, 250, 255),
            Font = new Font("Consolas", 9F),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        
        // msgid_plural
        lblMsgIdPlural = new Label
        {
            Location = new Point(15, 175),
            Size = new Size(500, 23),
            Text = "📌 msgid_plural (texto plural em inglês - se aplicável):",
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.DarkBlue
        };
        
        txtMsgIdPlural = new TextBox
        {
            Location = new Point(15, 203),
            Size = new Size(930, 100),
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            ReadOnly = true,
            BackColor = Color.FromArgb(240, 245, 255),
            Font = new Font("Consolas", 9F),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        
        // IsPlural indicator
        lblIsPlural = new Label
        {
            Location = new Point(15, 315),
            Size = new Size(400, 40),
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = Color.DarkBlue
        };
        
        tabOriginal.Controls.AddRange(new Control[] { 
            lblMsgId, txtMsgId, 
            lblMsgIdPlural, txtMsgIdPlural, 
            lblIsPlural 
        });
    }

    private void InitializeTabTranslations()
    {
        int yPos = 15;
        
        // ===== GRUPO: TRADUÇÕES ORIGINAIS =====
        grpOriginal = new GroupBox
        {
            Location = new Point(15, yPos),
            Size = new Size(930, 170),
            Text = "📄 Traduções Originais (do arquivo .po)",
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        
        lblOriginalMsgStr = new Label
        {
            Location = new Point(15, 25),
            Size = new Size(300, 20),
            Text = "msgstr[0] ou msgstr:",
            Font = new Font("Segoe UI", 9F, FontStyle.Bold)
        };
        
        txtOriginalMsgStr = new TextBox
        {
            Location = new Point(15, 48),
            Size = new Size(895, 50),
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            BackColor = Color.FromArgb(255, 250, 250),
            Font = new Font("Consolas", 9F),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        
        lblOriginalPlurals = new Label
        {
            Location = new Point(15, 108),
            Size = new Size(400, 20),
            Text = "msgstr[1], msgstr[2], ... (se plural):",
            Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
            ForeColor = Color.Gray
        };
        
        txtOriginalPlurals = new TextBox
        {
            Location = new Point(15, 128),
            Size = new Size(895, 30),
            ReadOnly = true,
            BackColor = Color.FromArgb(250, 250, 250),
            Font = new Font("Consolas", 8.5F),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        
        grpOriginal.Controls.AddRange(new Control[] { 
            lblOriginalMsgStr, txtOriginalMsgStr, 
            lblOriginalPlurals, txtOriginalPlurals 
        });
        
        yPos += 180;
        
        // ===== GRUPO: SUGESTÃO (LibreTranslate/Triagem) =====
        grpSuggestion = new GroupBox
        {
            Location = new Point(15, yPos),
            Size = new Size(930, 110),
            Text = "🔍 Sugestão (LibreTranslate / Triagem Local)",
            ForeColor = Color.DarkOrange,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        
        lblSuggestedMsgStr = new Label
        {
            Location = new Point(15, 25),
            Size = new Size(300, 20),
            Text = "Sugestão:",
            Font = new Font("Segoe UI", 9F, FontStyle.Bold)
        };
        
        txtSuggestedMsgStr = new TextBox
        {
            Location = new Point(15, 48),
            Size = new Size(700, 50),
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            ReadOnly = true,
            BackColor = Color.FromArgb(255, 250, 235),
            Font = new Font("Consolas", 9F),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        
        lblSimilarity = new Label
        {
            Location = new Point(730, 48),
            Size = new Size(180, 50),
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            ForeColor = Color.DarkMagenta,
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.FromArgb(245, 240, 250),
            BorderStyle = BorderStyle.FixedSingle,
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        
        grpSuggestion.Controls.AddRange(new Control[] { 
            lblSuggestedMsgStr, txtSuggestedMsgStr, 
            lblSimilarity 
        });
        
        yPos += 120;
        
        // ===== GRUPO: NOVA TRADUÇÃO (LLM/Editável) =====
        grpNewTranslation = new GroupBox
        {
            Location = new Point(15, yPos),
            Size = new Size(930, 200),
            Text = "✨ Nova Tradução (LLM ou Editada Manualmente) - EDITÁVEL",
            ForeColor = Color.DarkGreen,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
        };
        
        lblNewTranslation = new Label
        {
            Location = new Point(15, 30),
            Size = new Size(500, 20),
            Text = "Nova tradução (singular ou msgstr[0]):",
            Font = new Font("Segoe UI", 9F, FontStyle.Bold)
        };
        
        txtNewTranslation = new TextBox
        {
            Location = new Point(15, 53),
            Size = new Size(895, 70),
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            BackColor = Color.FromArgb(240, 255, 240),
            Font = new Font("Consolas", 9F, FontStyle.Bold),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        
        lblNewPlurals = new Label
        {
            Location = new Point(15, 133),
            Size = new Size(500, 20),
            Text = "Novas traduções plurais (msgstr[1], msgstr[2], ...) - separadas por |:",
            Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
            ForeColor = Color.DarkGreen
        };
        
        txtNewPlurals = new TextBox
        {
            Location = new Point(15, 156),
            Size = new Size(895, 35),
            BackColor = Color.FromArgb(245, 255, 245),
            Font = new Font("Consolas", 8.5F),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
        };
        
        grpNewTranslation.Controls.AddRange(new Control[] { 
            lblNewTranslation, txtNewTranslation, 
            lblNewPlurals, txtNewPlurals 
        });
        
        tabTranslations.Controls.AddRange(new Control[] { 
            grpOriginal, grpSuggestion, grpNewTranslation 
        });
    }

    private void InitializeTabMetadata()
    {
        int yPos = 15;
        
        // LineNumber, Key, Severity
        lblLineNumber = new Label
        {
            Location = new Point(15, yPos),
            Size = new Size(900, 25),
            Font = new Font("Segoe UI", 9F, FontStyle.Bold)
        };
        yPos += 30;
        
        lblKey = new Label
        {
            Location = new Point(15, yPos),
            Size = new Size(900, 25),
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = Color.Gray
        };
        yPos += 30;
        
        lblSeverity = new Label
        {
            Location = new Point(15, yPos),
            Size = new Size(900, 30),
            Font = new Font("Segoe UI", 10F, FontStyle.Bold)
        };
        yPos += 40;
        
        // Reason
        lblReason = new Label
        {
            Location = new Point(15, yPos),
            Size = new Size(900, 20),
            Text = "🔍 Motivo / Diagnóstico:",
            Font = new Font("Segoe UI", 9F, FontStyle.Bold)
        };
        yPos += 25;
        
        txtReason = new TextBox
        {
            Location = new Point(15, yPos),
            Size = new Size(930, 60),
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            ReadOnly = true,
            BackColor = Color.FromArgb(255, 255, 240),
            Font = new Font("Consolas", 9F),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        yPos += 70;
        
        // Comments
        lblComments = new Label
        {
            Location = new Point(15, yPos),
            Size = new Size(900, 20),
            Text = "💬 Comentários (#):",
            Font = new Font("Segoe UI", 9F, FontStyle.Bold)
        };
        yPos += 25;
        
        txtComments = new TextBox
        {
            Location = new Point(15, yPos),
            Size = new Size(930, 80),
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            ReadOnly = true,
            BackColor = Color.FromArgb(250, 250, 250),
            Font = new Font("Consolas", 8.5F),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        yPos += 90;
        
        // Extracted Comments
        lblExtractedComments = new Label
        {
            Location = new Point(15, yPos),
            Size = new Size(900, 20),
            Text = "📎 Comentários Extraídos (#.):",
            Font = new Font("Segoe UI", 9F, FontStyle.Bold)
        };
        yPos += 25;
        
        txtExtractedComments = new TextBox
        {
            Location = new Point(15, yPos),
            Size = new Size(930, 80),
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            ReadOnly = true,
            BackColor = Color.FromArgb(250, 250, 250),
            Font = new Font("Consolas", 8.5F),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
        };
        yPos += 90;
        
        // Flags
        chkShouldFix = new CheckBox
        {
            Location = new Point(15, yPos),
            Size = new Size(400, 25),
            Text = "⚠️ ShouldFix (deve ser corrigido)",
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Enabled = false
        };
        
        chkApplyFix = new CheckBox
        {
            Location = new Point(450, yPos),
            Size = new Size(400, 25),
            Text = "✅ ApplyFix (aplicar correção ao salvar)",
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.DarkGreen
        };
        
        tabMetadata.Controls.AddRange(new Control[] { 
            lblLineNumber, lblKey, lblSeverity, 
            lblReason, txtReason, 
            lblComments, txtComments, 
            lblExtractedComments, txtExtractedComments,
            chkShouldFix, chkApplyFix
        });
    }

    private void LoadData()
    {
        // Tab Original
        txtMsgId.Text = _entry.MsgId;
        txtMsgIdPlural.Text = _entry.MsgIdPlural ?? "(nenhum - entrada singular)";
        lblIsPlural.Text = _entry.IsPlural 
            ? "✅ Esta é uma entrada PLURAL (tem msgid_plural)" 
            : "ℹ️ Esta é uma entrada SINGULAR (sem plural)";
        lblIsPlural.ForeColor = _entry.IsPlural ? Color.DarkBlue : Color.Gray;
        
        // Tab Translations - Original
        txtOriginalMsgStr.Text = _entry.OriginalMsgStr;
        if (_entry.IsPlural && _entry.OriginalPluralTranslations.Count > 1)
        {
            txtOriginalPlurals.Text = string.Join(" | ", _entry.OriginalPluralTranslations.Skip(1));
        }
        else
        {
            txtOriginalPlurals.Text = "(nenhum)";
        }
        
        // Tab Translations - Suggestion
        txtSuggestedMsgStr.Text = _entry.SuggestedMsgStr ?? "(nenhuma)";
        if (_entry.Similarity.HasValue)
        {
            lblSimilarity.Text = $"Similaridade:\n{_entry.Similarity.Value:P0}";
            
            // Colorir baseado na similaridade
            if (_entry.Similarity.Value < 0.30)
                lblSimilarity.BackColor = Color.FromArgb(255, 230, 230);
            else if (_entry.Similarity.Value < 0.50)
                lblSimilarity.BackColor = Color.FromArgb(255, 245, 230);
            else if (_entry.Similarity.Value < 0.90)
                lblSimilarity.BackColor = Color.FromArgb(255, 255, 230);
            else
                lblSimilarity.BackColor = Color.FromArgb(230, 255, 230);
        }
        else
        {
            lblSimilarity.Text = "N/A";
            lblSimilarity.BackColor = Color.FromArgb(240, 240, 240);
        }
        
        // Tab Translations - New
        txtNewTranslation.Text = _entry.NewTranslation ?? "";
        if (_entry.IsPlural && _entry.NewPluralTranslations != null && _entry.NewPluralTranslations.Count > 1)
        {
            txtNewPlurals.Text = string.Join(" | ", _entry.NewPluralTranslations.Skip(1));
        }
        else
        {
            txtNewPlurals.Text = "";
        }
        
        // Tab Metadata
        lblLineNumber.Text = $"📍 Linha: {_entry.LineNumber}";
        lblKey.Text = $"🔑 Chave: {_entry.Key}";
        lblSeverity.Text = $"⚠️ Severidade: {_entry.Severity}";
        lblSeverity.ForeColor = _entry.Severity switch
        {
            IssueSeverity.Critical => Color.DarkRed,
            IssueSeverity.High => Color.DarkOrange,
            IssueSeverity.Medium => Color.DarkGoldenrod,
            IssueSeverity.Low => Color.DarkGreen,
            _ => Color.Gray
        };
        
        txtReason.Text = _entry.Reason ?? "(nenhum)";
        txtComments.Text = _entry.Comments.Any() 
            ? string.Join(Environment.NewLine, _entry.Comments) 
            : "(nenhum)";
        txtExtractedComments.Text = _entry.ExtractedComments.Any() 
            ? string.Join(Environment.NewLine, _entry.ExtractedComments) 
            : "(nenhum)";
        
        chkShouldFix.Checked = _entry.ShouldFix;
        chkApplyFix.Checked = _entry.ApplyFix;
        
        // Ajustar título do form
        this.Text = $"✏️ Editar Entrada - Linha {_entry.LineNumber}";
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        // Salvar edições de volta no entry
        _entry.OriginalMsgStr = txtOriginalMsgStr.Text;
        _entry.NewTranslation = string.IsNullOrWhiteSpace(txtNewTranslation.Text) ? null : txtNewTranslation.Text;
        
        // Processar traduções plurais se houver
        if (_entry.IsPlural && !string.IsNullOrWhiteSpace(txtNewPlurals.Text))
        {
            var plurals = txtNewPlurals.Text.Split('|', StringSplitOptions.TrimEntries);
            _entry.NewPluralTranslations = new List<string> { _entry.NewTranslation ?? "" };
            _entry.NewPluralTranslations.AddRange(plurals);
        }
        
        _entry.ApplyFix = chkApplyFix.Checked;
        
        // Se há nova tradução, marcar para aplicar
        if (!string.IsNullOrWhiteSpace(_entry.NewTranslation))
        {
            _entry.ShouldFix = true;
        }

        this.DialogResult = DialogResult.OK;
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        this.DialogResult = DialogResult.Cancel;
    }
}
#pragma warning restore CS8618
