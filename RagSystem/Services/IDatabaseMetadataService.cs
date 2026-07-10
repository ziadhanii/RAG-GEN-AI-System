namespace RagSystem.Services;

public interface IDatabaseMetadataService
{
    Task<List<string>> GetUserTablesAsync();
}
