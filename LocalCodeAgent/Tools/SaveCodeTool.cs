using LocalCodeAgent.Models;
using LocalCodeAgent.Services;

namespace LocalCodeAgent.Agents.Tools;

public class SaveCodeTool : IAgentTool
{
    private readonly IQdrantService _qdrant;
    public string Name => "save_code";
    public string Description => "Save fixed or reviewed code to memory with path.";

    public SaveCodeTool(IQdrantService qdrant) => _qdrant = qdrant;

    public async Task<string> ExecuteAsync(Dictionary<string, object> args)
    {
        var code = args["code"].ToString()!;
        var path = args["path"].ToString() ?? "unknown.cs";

        var chunk = new DocumentChunk(
            Id: Guid.NewGuid().ToString(),
            Text: code,
            Metadata: new() { ["path"] = path }
        );

        await _qdrant.UpsertAsync("code_memory", new[] { chunk });
        return "Saved to memory.";
    }
}