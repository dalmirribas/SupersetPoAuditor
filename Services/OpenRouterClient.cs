using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using SupersetPoAuditor.Models;

namespace SupersetPoAuditor.Services;

public class OpenRouterClient
{
    private static readonly HttpClient _httpClient = new();
    private readonly string _apiKey;
    private readonly string _model;
    private readonly string _customPrompt;
    private const string BaseUrl = "https://openrouter.ai/api/v1/chat/completions";
    
    public event Action<string>? OnLog;

    public OpenRouterClient(string apiKey, string model, string? customPrompt = null)
    {
        _apiKey = apiKey;
        _model = model;
        _customPrompt = customPrompt ?? GetDefaultPrompt();
    }

    public async Task<LlmResponse?> AuditTranslationAsync(string msgId, string msgStr, CancellationToken cancellationToken = default, int retries = 2)
    {
        var prompt = BuildPrompt(msgId, msgStr);

        for (int attempt = 0; attempt <= retries; attempt++)
        {
            try
            {
                var request = new OpenRouterRequest
                {
                    Model = _model,
                    Messages = new List<Models.Message>
                    {
                        new Models.Message { Role = "system", Content = "Tradutor profissional EN->PT-BR. Responda APENAS com JSON válido." },
                        new Models.Message { Role = "user", Content = prompt }
                    }
                };

                var httpRequest = new HttpRequestMessage(HttpMethod.Post, BaseUrl);
                httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
                httpRequest.Headers.Add("HTTP-Referer", "https://github.com/superset-po-auditor");
                httpRequest.Headers.Add("X-Title", "SupersetPoAuditor");
                httpRequest.Content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");

                var response = await _httpClient.SendAsync(httpRequest, cancellationToken);

                if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests && attempt < retries)
                {
                    await Task.Delay(1000 * (attempt + 1), cancellationToken);
                    continue;
                }

                var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    OnLog?.Invoke($"❌ Erro HTTP {(int)response.StatusCode}: {response.StatusCode}");
                    OnLog?.Invoke($"📄 Resposta: {responseBody}");
                    
                    // Tentar parsear erro do OpenRouter
                    try
                    {
                        var errorResponse = JsonSerializer.Deserialize<OpenRouterErrorResponse>(responseBody);
                        if (errorResponse?.Error != null)
                        {
                            OnLog?.Invoke($"🔴 OpenRouter: {errorResponse.Error.Message} (Code: {errorResponse.Error.Code})");
                        }
                    }
                    catch { }
                    
                    return null;
                }

                var openRouterResponse = JsonSerializer.Deserialize<OpenRouterResponse>(responseBody);

                if (openRouterResponse?.Choices == null || openRouterResponse.Choices.Count == 0)
                    return null;

                var content = openRouterResponse.Choices[0].Message.Content;
                return ParseLlmResponse(content);
            }
            catch (Exception) when (attempt < retries)
            {
                await Task.Delay(1000 * (attempt + 1), cancellationToken);
            }
        }

        return null;
    }

    public async Task<LlmResponse?> AuditPluralTranslationAsync(string msgId, string msgIdPlural, CancellationToken cancellationToken = default, int retries = 2)
    {
        var prompt = BuildPluralPrompt(msgId, msgIdPlural);

        for (int attempt = 0; attempt <= retries; attempt++)
        {
            try
            {
                var request = new OpenRouterRequest
                {
                    Model = _model,
                    Messages = new List<Models.Message>
                    {
                        new Models.Message { Role = "system", Content = "Tradutor profissional EN->PT-BR. Responda APENAS com JSON válido." },
                        new Models.Message { Role = "user", Content = prompt }
                    }
                };

                var httpRequest = new HttpRequestMessage(HttpMethod.Post, BaseUrl);
                httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
                httpRequest.Headers.Add("HTTP-Referer", "https://github.com/superset-po-auditor");
                httpRequest.Headers.Add("X-Title", "SupersetPoAuditor");
                httpRequest.Content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");

                var response = await _httpClient.SendAsync(httpRequest, cancellationToken);

                if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests && attempt < retries)
                {
                    await Task.Delay(1000 * (attempt + 1), cancellationToken);
                    continue;
                }

                var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    OnLog?.Invoke($"❌ Erro HTTP {(int)response.StatusCode}: {response.StatusCode}");
                    OnLog?.Invoke($"📄 Resposta: {responseBody}");
                    
                    try
                    {
                        var errorResponse = JsonSerializer.Deserialize<OpenRouterErrorResponse>(responseBody);
                        if (errorResponse?.Error != null)
                        {
                            OnLog?.Invoke($"🔴 OpenRouter: {errorResponse.Error.Message} (Code: {errorResponse.Error.Code})");
                        }
                    }
                    catch { }
                    
                    return null;
                }

                var openRouterResponse = JsonSerializer.Deserialize<OpenRouterResponse>(responseBody);

                if (openRouterResponse?.Choices == null || openRouterResponse.Choices.Count == 0)
                    return null;

                var content = openRouterResponse.Choices[0].Message.Content;
                return ParseLlmResponse(content);
            }
            catch (Exception) when (attempt < retries)
            {
                await Task.Delay(1000 * (attempt + 1), cancellationToken);
            }
        }

        return null;
    }

    private static string GetDefaultPrompt()
    {
        return @"Traduza para PT-BR (Apache Superset):

""{0}""

Retorne JSON:
{{""fix"":true,""msgstr"":""sua tradução"",""reason"":""ok""}}

PRESERVE EXATAMENTE: placeholders %(...)s/d, \n, espaços, indentação, tags HTML";
    }

    private string BuildPrompt(string msgId, string msgStr)
    {
        // msgStr não é mais usado - tradução direta sem enviesar com tradução atual
        return string.Format(_customPrompt, msgId);
    }
    
    private string BuildPluralPrompt(string msgId, string msgIdPlural)
    {
        return $@"Traduza para PT-BR (Apache Superset) - FORMA PLURAL:

SINGULAR: ""{msgId}""
PLURAL: ""{msgIdPlural}""

Retorne JSON com array de 2 traduções:
{{""fix"":true,""msgstr"":[""tradução singular"",""tradução plural""],""reason"":""ok""}}

PRESERVE EXATAMENTE: placeholders %(...)s/d, \n, espaços inicio e fim, indentação, tags HTML e elementos que não são traduziveis";
    }
    
    private string BuildPluralBatchPrompt(List<(string msgId, string msgIdPlural, string key)> entries)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Traduza {entries.Count} textos PLURAIS EN->PT-BR (Apache Superset):");
        sb.AppendLine();
        
        for (int i = 0; i < entries.Count; i++)
        {
            sb.AppendLine($"{i + 1}.");
            sb.AppendLine($"   SINGULAR: \"{entries[i].msgId}\"");
            sb.AppendLine($"   PLURAL: \"{entries[i].msgIdPlural}\"");
        }
        
        sb.AppendLine();
        sb.AppendLine("Retorne array JSON com objetos contendo array de 2 traduções cada:");
        sb.AppendLine($"[{{\"fix\":true,\"msgstr\":[\"tradução singular\",\"tradução plural\"],\"reason\":\"ok\"}}, ... ({entries.Count} objetos)]");
        sb.AppendLine();
        sb.AppendLine("PRESERVE EXATAMENTE: placeholders %(...)s/d, \\n, espaços inicio e fim, indentação, tags HTML e elementos que não são traduziveis");
        
        return sb.ToString();
    }
    
    public async Task<List<LlmBatchResult>> AuditTranslationBatchAsync(List<(string msgId, string msgStr, string key)> entries, CancellationToken cancellationToken = default)
    {
        var results = new List<LlmBatchResult>();
        
        if (entries.Count == 0)
            return results;

        try
        {
            var batchPrompt = BuildBatchPrompt(entries);
            
            var request = new OpenRouterRequest
            {
                Model = _model,
                Messages = new List<Models.Message>
                {
                    new Models.Message { Role = "system", Content = "Tradutor profissional EN->PT-BR. Responda APENAS com JSON array." },
                    new Models.Message { Role = "user", Content = batchPrompt }
                }
            };

            var httpRequest = new HttpRequestMessage(HttpMethod.Post, BaseUrl);
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
            httpRequest.Headers.Add("HTTP-Referer", "https://github.com/superset-po-auditor");
            httpRequest.Headers.Add("X-Title", "SupersetPoAuditor");
            httpRequest.Content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");

            var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                OnLog?.Invoke($"❌ Erro no lote: HTTP {(int)response.StatusCode}");
                OnLog?.Invoke($"📄 {responseBody}");
                return results;
            }

            var openRouterResponse = JsonSerializer.Deserialize<OpenRouterResponse>(responseBody);
            if (openRouterResponse?.Choices == null || openRouterResponse.Choices.Count == 0)
                return results;

            var content = openRouterResponse.Choices[0].Message.Content;
            var batchResponses = ParseBatchResponse(content);
            
            for (int i = 0; i < Math.Min(entries.Count, batchResponses.Count); i++)
            {
                results.Add(new LlmBatchResult
                {
                    Key = entries[i].key,
                    Response = batchResponses[i]
                });
            }
        }
        catch (Exception ex)
        {
            OnLog?.Invoke($"❌ Erro no lote: {ex.Message}");
        }

        return results;
    }

    public async Task<List<LlmBatchResult>> AuditPluralTranslationBatchAsync(List<(string msgId, string msgIdPlural, string key)> entries, CancellationToken cancellationToken = default)
    {
        var results = new List<LlmBatchResult>();
        
        if (entries.Count == 0)
            return results;

        try
        {
            var batchPrompt = BuildPluralBatchPrompt(entries);
            
            var request = new OpenRouterRequest
            {
                Model = _model,
                Messages = new List<Models.Message>
                {
                    new Models.Message { Role = "system", Content = "Tradutor profissional EN->PT-BR. Responda APENAS com JSON array." },
                    new Models.Message { Role = "user", Content = batchPrompt }
                }
            };

            var httpRequest = new HttpRequestMessage(HttpMethod.Post, BaseUrl);
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
            httpRequest.Headers.Add("HTTP-Referer", "https://github.com/superset-po-auditor");
            httpRequest.Headers.Add("X-Title", "SupersetPoAuditor");
            httpRequest.Content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");

            var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                OnLog?.Invoke($"❌ Erro no lote plural: HTTP {(int)response.StatusCode}");
                OnLog?.Invoke($"📄 {responseBody}");
                return results;
            }

            var openRouterResponse = JsonSerializer.Deserialize<OpenRouterResponse>(responseBody);
            if (openRouterResponse?.Choices == null || openRouterResponse.Choices.Count == 0)
                return results;

            var content = openRouterResponse.Choices[0].Message.Content;
            var batchResponses = ParseBatchResponse(content);
            
            for (int i = 0; i < Math.Min(entries.Count, batchResponses.Count); i++)
            {
                results.Add(new LlmBatchResult
                {
                    Key = entries[i].key,
                    Response = batchResponses[i]
                });
            }
        }
        catch (Exception ex)
        {
            OnLog?.Invoke($"❌ Erro no lote plural: {ex.Message}");
        }

        return results;
    }

    private string BuildBatchPrompt(List<(string msgId, string msgStr, string key)> entries)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Traduza {entries.Count} textos EN->PT-BR (Apache Superset):");
        sb.AppendLine();
        
        for (int i = 0; i < entries.Count; i++)
        {
            sb.AppendLine($"{i + 1}. \"{entries[i].msgId}\"");
        }
        
        sb.AppendLine();
        sb.AppendLine("Retorne array JSON:");
        sb.AppendLine("[{\"fix\":true,\"msgstr\":\"tradução pt-BR\",\"reason\":\"ok\"}, ...]");
        sb.AppendLine("PRESERVE EXATAMENTE: placeholders %(...)s/d, \n, espaços inicio e fim, indentação, tags HTML e elementos que não são traduziveis");
        
        return sb.ToString();
    }

    private List<LlmResponse> ParseBatchResponse(string content)
    {
        try
        {
            var arrayStart = content.IndexOf('[');
            var arrayEnd = content.LastIndexOf(']');
            
            if (arrayStart >= 0 && arrayEnd > arrayStart)
            {
                var jsonContent = content.Substring(arrayStart, arrayEnd - arrayStart + 1);
                return JsonSerializer.Deserialize<List<LlmResponse>>(jsonContent) ?? new List<LlmResponse>();
            }

            return JsonSerializer.Deserialize<List<LlmResponse>>(content) ?? new List<LlmResponse>();
        }
        catch
        {
            return new List<LlmResponse>();
        }
    }

    private LlmResponse? ParseLlmResponse(string content)
    {
        try
        {
            // Tentar extrair JSON se houver texto ao redor
            var jsonStart = content.IndexOf('{');
            var jsonEnd = content.LastIndexOf('}');
            
            if (jsonStart >= 0 && jsonEnd > jsonStart)
            {
                var jsonContent = content.Substring(jsonStart, jsonEnd - jsonStart + 1);
                var response = JsonSerializer.Deserialize<LlmResponse>(jsonContent);
                
                // VALIDAÇÃO: Se LLM sugere mudança mas marcou fix=false, corrige
                if (response != null && !response.Fix && response.Msgstr != null)
                {
                    var hasMsgstr = response.Msgstr is string str && !string.IsNullOrWhiteSpace(str) ||
                                   response.Msgstr is List<string> list && list.Any();
                    
                    if (hasMsgstr)
                    {
                        // LLM forneceu uma nova tradução mas marcou fix=false (inconsistente)
                        OnLog?.Invoke($"⚠️ LLM inconsistente: fix=false mas forneceu msgstr. Corrigindo para fix=true.");
                        response.Fix = true;
                    }
                }
                
                // VALIDAÇÃO: Se reason indica problema mas fix=false, corrige
                if (response != null && !response.Fix && response.Reason != null)
                {
                    var problemIndicators = new[] { 
                        "deveria", "deve", "melhor", "incorret", "errad", "problem",
                        "manter", "traduzir", "corrigir", "ideal", "recomend",
                        "não é", "evitar"
                    };
                    
                    var reasonLower = response.Reason.ToLowerInvariant();
                    if (problemIndicators.Any(indicator => reasonLower.Contains(indicator)))
                    {
                        OnLog?.Invoke($"⚠️ LLM inconsistente: fix=false mas reason indica problema ('{response.Reason}'). Considerando como erro.");
                        // Não altera fix aqui, apenas registra. Usuário decide.
                    }
                }
                
                return response;
            }

            return JsonSerializer.Deserialize<LlmResponse>(content);
        }
        catch
        {
            return null;
        }
    }
}

