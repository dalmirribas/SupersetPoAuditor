using System.Net.Http.Json;
using System.Text.Json;
using SupersetPoAuditor.Models;

namespace SupersetPoAuditor.Services;

public class LibreTranslateClient
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;

    public LibreTranslateClient(string baseUrl)
    {
        _baseUrl = baseUrl.TrimEnd('/');
        _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
    }

    public async Task<string?> TranslateAsync(string text, CancellationToken cancellationToken = default)
    {
        try
        {
            var request = new LibreTranslateRequest { Text = text, Source = "en", Target = "pt" };
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/translate", request, cancellationToken);
            
            if (!response.IsSuccessStatusCode)
                return null;

            var result = await response.Content.ReadFromJsonAsync<LibreTranslateResponse>(cancellationToken: cancellationToken);
            return result?.TranslatedText;
        }
        catch
        {
            return null;
        }
    }
}

