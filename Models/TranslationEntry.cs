namespace SupersetPoAuditor.Models;

public class TranslationEntry
{
    public int LineNumber { get; set; }
    public string Key { get; set; } = string.Empty;
    public string MsgId { get; set; } = string.Empty;
    public string OriginalMsgStr { get; set; } = string.Empty;
    public string? SuggestedMsgStr { get; set; }  // Sugestão do LibreTranslate ou triagem local
    public string? NewTranslation { get; set; }   // Nova tradução do LLM (a que será salva)
    public double? Similarity { get; set; }       // Similaridade calculada (0.0 a 1.0)
    public string? Reason { get; set; }
    public bool ShouldFix { get; set; }
    public bool ApplyFix { get; set; }
    public IssueSeverity Severity { get; set; } = IssueSeverity.None;
    public List<string> Comments { get; set; } = new();
    public List<string> ExtractedComments { get; set; } = new();
    
    // ===== SUPORTE A PLURAIS =====
    public bool IsPlural { get; set; } = false;
    public string? MsgIdPlural { get; set; }  // msgid_plural do .po
    public List<string> OriginalPluralTranslations { get; set; } = new();  // msgstr[0], msgstr[1], ...
    public List<string>? NewPluralTranslations { get; set; }  // Novas traduções do LLM para plural
}

