using LocalCodeAgent.Models;
using LocalCodeAgent.Services;

namespace LocalCodeAgent.Agents.Tools;

public class SearchMemoryTool : IAgentTool
{
    private readonly IQdrantService _qdrant;
    private readonly IOllamaService _ollama;
    public string Name => "search_memory";
    public string Description => "Search past fixes and code patterns.";

    public SearchMemoryTool(IQdrantService qdrant, IOllamaService ollama)
    {
        _qdrant = qdrant;
        _ollama = ollama;
    }

    public async Task<string> ExecuteAsync(Dictionary<string, object> args)
    {
        var query = args["query"].ToString()!;
        var vec = await _ollama.GetEmbeddingAsync(query);
        var results = await _qdrant.SearchAsync("code_memory", vec, 3);

        return string.Join("\n\n", results.Select(r =>
            $"// From: {r.Metadata["path"]}\n{r.Text}"));
    }
}