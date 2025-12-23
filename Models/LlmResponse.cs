using System.Text.Json;
using System.Text.Json.Serialization;

namespace SupersetPoAuditor.Models;

public class LlmResponse
{
    [JsonPropertyName("fix")]
    public bool Fix { get; set; }

    [JsonPropertyName("msgstr")]
    [JsonConverter(typeof(MsgstrConverter))]
    public object? Msgstr { get; set; }  // Pode ser string ou List<string> (para plurais)

    [JsonPropertyName("reason")]
    public string? Reason { get; set; }
    
    // Helpers para facilitar o uso
    public string? GetSingleMsgstr() => Msgstr as string;
    public List<string>? GetPluralMsgstr() => Msgstr as List<string>;
    public bool IsPlural() => Msgstr is List<string>;
}

// Conversor customizado para aceitar string ou array
public class MsgstrConverter : JsonConverter<object>
{
    public override object? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            return reader.GetString();
        }
        else if (reader.TokenType == JsonTokenType.StartArray)
        {
            var list = new List<string>();
            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndArray)
                    break;
                if (reader.TokenType == JsonTokenType.String)
                    list.Add(reader.GetString() ?? string.Empty);
            }
            return list;
        }
        return null;
    }

    public override void Write(Utf8JsonWriter writer, object value, JsonSerializerOptions options)
    {
        if (value is string str)
        {
            writer.WriteStringValue(str);
        }
        else if (value is List<string> list)
        {
            writer.WriteStartArray();
            foreach (var item in list)
                writer.WriteStringValue(item);
            writer.WriteEndArray();
        }
        else
        {
            writer.WriteNullValue();
        }
    }
}

public class LlmBatchResult
{
    public string Key { get; set; } = string.Empty;
    public LlmResponse? Response { get; set; }
}

public class OpenRouterErrorResponse
{
    [JsonPropertyName("error")]
    public OpenRouterError? Error { get; set; }
    
    [JsonPropertyName("user_id")]
    public string? UserId { get; set; }
}

public class OpenRouterError
{
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;
    
    [JsonPropertyName("code")]
    public int Code { get; set; }
}

