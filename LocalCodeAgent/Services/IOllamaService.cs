namespace LocalCodeAgent.Services;

public interface IOllamaService
{
    Task<string> GenerateAsync(string prompt, string model = "llama3");
    Task<float[]> GetEmbeddingAsync(string text, string model = "nomic-embed-text");
}