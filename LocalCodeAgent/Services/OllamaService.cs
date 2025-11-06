using System.Text;
using System.Text.Json;

namespace LocalCodeAgent.Services;

public class OllamaService : IOllamaService
{
    private readonly HttpClient _http;

    public OllamaService(HttpClient http) => _http = http;

    public async Task<string> GenerateAsync(string prompt, string model = "llama3.2")
    {
        try
        {
            var payload = new { model, prompt, stream = false };
            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            var res = await _http.PostAsync("/api/generate", content);
            
            if (!res.IsSuccessStatusCode)
            {
                var error = await res.Content.ReadAsStringAsync();
                throw new HttpRequestException(
                    $"Ollama API error (Status: {res.StatusCode}). " +
                    $"Make sure Ollama is running at {_http.BaseAddress}. " +
                    $"Error: {error}");
            }
            
            var json = await res.Content.ReadFromJsonAsync<JsonElement>();
            return json.GetProperty("response").GetString()!;
        }
        catch (HttpRequestException ex) when (ex.Message.Contains("Connection refused") || ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            throw new InvalidOperationException(
                $"Cannot connect to Ollama service at {_http.BaseAddress}. " +
                "Please ensure Ollama is installed and running. " +
                "Start it with 'ollama serve' command.", ex);
        }
    }

    public async Task<float[]> GetEmbeddingAsync(string text, string model = "nomic-embed-text")
    {
        try
        {
            var payload = new { model, prompt = text };
            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            var res = await _http.PostAsync("/api/embeddings", content);
            
            if (!res.IsSuccessStatusCode)
            {
                var error = await res.Content.ReadAsStringAsync();
                throw new HttpRequestException(
                    $"Ollama API error (Status: {res.StatusCode}). " +
                    $"Make sure Ollama is running at {_http.BaseAddress}. " +
                    $"Error: {error}");
            }
            
            var json = await res.Content.ReadFromJsonAsync<JsonElement>();
            return json.GetProperty("embedding").EnumerateArray()
                .Select(x => (float)x.GetDouble()).ToArray();
        }
        catch (HttpRequestException ex) when (ex.Message.Contains("Connection refused"))
        {
            throw new InvalidOperationException(
                $"Cannot connect to Ollama service at {_http.BaseAddress}. " +
                "Please ensure Ollama is installed and running. " +
                "Start it with 'ollama serve' command.", ex);
        }
    }
}