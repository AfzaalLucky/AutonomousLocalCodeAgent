using LocalCodeAgent.Models;

namespace LocalCodeAgent.Services;

public interface IQdrantService
{
    Task UpsertAsync(string collection, IEnumerable<DocumentChunk> chunks);
    Task<List<DocumentChunk>> SearchAsync(string collection, float[] vector, int limit = 5);
}