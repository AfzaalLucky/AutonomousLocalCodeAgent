using LocalCodeAgent.Models;
using Qdrant.Client;
using Qdrant.Client.Grpc;

namespace LocalCodeAgent.Services;

public class QdrantService : IQdrantService
{
    private readonly QdrantClient _client;
    private readonly IOllamaService _ollama;
    private readonly string _collection;

    public QdrantService(QdrantClient client, IOllamaService ollama, IConfiguration config)
    {
        _client = client;
        _ollama = ollama;
        _collection = config["Qdrant:Collection"]!;
    }

    public async Task UpsertAsync(string collection, IEnumerable<DocumentChunk> chunks)
    {
        try
        {
            await _client.GetCollectionInfoAsync(_collection);
        }
        catch
        {
            await _client.CreateCollectionAsync(_collection, new VectorParams { Size = 768, Distance = Distance.Cosine });
        }

        var points = new List<PointStruct>();
        foreach (var c in chunks)
        {
            var vec = await _ollama.GetEmbeddingAsync(c.Text);
            points.Add(new PointStruct
            {
                Id = new PointId { Uuid = c.Id },
                Vectors = vec,
                Payload = { ["text"] = c.Text, ["path"] = c.Metadata.GetValueOrDefault("path", "") }
            });
        }
        await _client.UpsertAsync(_collection, points);
    }

    public async Task<List<DocumentChunk>> SearchAsync(string collection, float[] vector, int limit = 5)
    {
        var res = await _client.SearchAsync(_collection, vector, limit: (ulong)limit, payloadSelector: true);
        return res.Select(r => new DocumentChunk(
            Id: r.Id.ToString(),
            Text: r.Payload["text"].ToString()!,
            Metadata: new() { ["path"] = r.Payload["path"].ToString()! }
        )).ToList();
    }
}