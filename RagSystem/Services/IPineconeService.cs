using RagSystem.Models;

namespace RagSystem.Services;

public interface IPineconeService
{
    Task UpsertChunksAsync(List<(string id, string text)> chunks);
    Task<List<SearchResultVM>> QueryAsync(string queryText, int topK = 5);
}
