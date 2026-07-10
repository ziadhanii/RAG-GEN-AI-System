namespace RagSystem.Services;

public interface ISqlIngestionService
{
    Task<(int rowsProcessed, int chunksUpserted)> IngestAsync(string? query = null, int chunkSize = 500);
    Task<(int rowsProcessed, int chunksUpserted)> IngestTableAsync(string tableName, int chunkSize = 500);
}
