using Pinecone;
using RagSystem.Models;
using RagSystem.Services;

public class PineconeService : IPineconeService
{
    private readonly PineconeClient _client;
    private readonly IEmbeddingService _embeddingService;
    private readonly string _indexName;

    public PineconeService(IConfiguration config, IEmbeddingService embeddingService)
    {
        _client = new PineconeClient(config["Pinecone:ApiKey"]!);
        _embeddingService = embeddingService;
        _indexName = config["Pinecone:IndexName"]!;
    }

    public async Task UpsertChunksAsync(List<(string id, string text)> chunks)
    {
        var index = _client.Index(_indexName);
        var vectors = new List<Vector>();

        foreach (var (id, text) in chunks)
        {
            var embedding = await _embeddingService.GetEmbeddingAsync(text);

            vectors.Add(new Vector
            {
                Id = id,
                Values = embedding,
                Metadata = new Metadata { ["text"] = text }
            });
        }

        await index.UpsertAsync(new UpsertRequest { Vectors = vectors });
    }

    public async Task<List<SearchResultVM>> QueryAsync(string queryText, int topK = 5)
    {
        var index = _client.Index(_indexName);
        var queryEmbedding = await _embeddingService.GetEmbeddingAsync(queryText);

        var result = await index.QueryAsync(new QueryRequest
        {
            Vector = queryEmbedding,
            TopK = (uint)topK,
            IncludeMetadata = true
        });

        var matches = result.Matches ?? [];

        return matches
            .Where(m => m.Metadata is not null && m.Score >= 0.1f)
            .Select(m => new SearchResultVM
            {
                Text = m.Metadata!["text"]?.ToString() ?? string.Empty,
                Score = m.Score ?? 0f
            })
            .ToList();
    }
}
