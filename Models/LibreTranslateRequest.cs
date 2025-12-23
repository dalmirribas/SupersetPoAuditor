using System.Text.Json.Serialization;

namespace SupersetPoAuditor.Models;

public class LibreTranslateRequest
{
    [JsonPropertyName("q")]
    public string Text { get; set; } = string.Empty;

    [JsonPropertyName("source")]
    public string Source { get; set; } = "en";

    [JsonPropertyName("target")]
    public string Target { get; set; } = "pt";

    [JsonPropertyName("format")]
    public string Format { get; set; } = "text";
}

public class LibreTranslateResponse
{
    [JsonPropertyName("translatedText")]
    public string TranslatedText { get; set; } = string.Empty;
}

