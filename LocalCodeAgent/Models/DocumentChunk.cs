namespace LocalCodeAgent.Models;

public record DocumentChunk(string Id, string Text, Dictionary<string, string> Metadata);