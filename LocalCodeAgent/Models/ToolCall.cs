namespace LocalCodeAgent.Models;

public record ToolCall(string Name, Dictionary<string, object> Args);