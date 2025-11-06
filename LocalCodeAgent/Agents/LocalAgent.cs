using LocalCodeAgent.Services;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace LocalCodeAgent.Agents;

public class LocalAgent
{
    private readonly IOllamaService _ollama;
    private readonly List<IAgentTool> _tools;
    private const int MaxSteps = 15;

    public LocalAgent(IOllamaService ollama, IEnumerable<IAgentTool> tools)
    {
        _ollama = ollama;
        _tools = tools.ToList();
    }

    public async Task<string> ReviewCodeAsync(string directory)
    {
        // Inside ReviewCodeAsync method, update task:
        // Update task inside ReviewCodeAsync
        var task = $"""
                    You are an autonomous C# code reviewer.
                    Directory: {directory}
                    1. Use 'list_backups' to check existing backups
                    2. Scan .cs files
                    3. For issues:
                       - 'auto_fix' → creates backup
                       - 'run_code' → verify
                       - if fails → 'restore_file'
                    4. Final report in <answer>...</answer>
                    """;

        var messages = new List<string> { task };
        var toolDesc = string.Join("\n", _tools.Select(t => $"- {t.Name}: {t.Description}"));

        for (int i = 0; i < MaxSteps; i++)
        {
            var prompt = $"""
                Tools:
                {toolDesc}

                Conversation:
                {string.Join("\n", messages.TakeLast(10))}

                Next step:
                """;

            var response = await _ollama.GenerateAsync(prompt, "llama3.2:latest");
            messages.Add($"Assistant: {response}");

            // Tool call detection
            var toolMatch = Regex.Match(response, @"\{.*""name""\s*:\s*""([^""]+)""");
            if (toolMatch.Success)
            {
                var name = toolMatch.Groups[1].Value;
                var tool = _tools.FirstOrDefault(t => t.Name == name);
                if (tool != null)
                {
                    var jsonMatch = Regex.Match(response, @"(\{.*\})", RegexOptions.Singleline);
                    if (jsonMatch.Success)
                    {
                        var args = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonMatch.Groups[1].Value)!;
                        var output = await tool.ExecuteAsync(args);
                        messages.Add($"Tool({name}): {output}");
                        continue;
                    }
                }
            }

            // Final answer
            var answer = Regex.Match(response, @"<answer>(.*?)</answer>", RegexOptions.Singleline);
            if (answer.Success)
                return answer.Groups[1].Value.Trim();
        }

        return "Auto-fix cycle completed (max steps reached).";
    }
}