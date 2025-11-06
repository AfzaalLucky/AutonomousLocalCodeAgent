using LocalCodeAgent.Models;

namespace LocalCodeAgent.Agents.Tools;

public class ScanLocalCodeTool : IAgentTool
{
    public string Name => "scan_local_code";
    public string Description => "Scan all .cs files in a directory and return their content with paths.";

    public Task<string> ExecuteAsync(Dictionary<string, object> args)
    {
        var dir = args["directory"].ToString()!;
        if (!Directory.Exists(dir)) return Task.FromResult("Directory not found.");

        var files = Directory.GetFiles(dir, "*.cs", SearchOption.AllDirectories);
        var result = new List<string>();

        foreach (var f in files.Take(20)) // limit
        {
            var code = File.ReadAllText(f);
            result.Add($"--- File: {Path.GetRelativePath(dir, f)} ---\n{code}");
        }

        return Task.FromResult(string.Join("\n\n", result));
    }
}