using Microsoft.Data.SqlClient;

namespace RagSystem.Services;

public class DatabaseMetadataService : IDatabaseMetadataService
{
    private readonly IConfiguration _config;

    public DatabaseMetadataService(IConfiguration config)
    {
        _config = config;
    }

    public async Task<List<string>> GetUserTablesAsync()
    {
        var connStr = ResolveConnectionString();
        if (string.IsNullOrWhiteSpace(connStr))
            throw new InvalidOperationException("SqlServer:ConnectionString is not configured.");

        var tables = new List<string>();

        await using var conn = new SqlConnection(connStr);
        await conn.OpenAsync();

        const string sql = @"SELECT s.name AS SchemaName, t.name AS TableName
FROM sys.tables t
JOIN sys.schemas s ON t.schema_id = s.schema_id
WHERE t.is_ms_shipped = 0
ORDER BY s.name, t.name";

        await using var cmd = new SqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            tables.Add($"{reader.GetString(0)}.{reader.GetString(1)}");
        }

        return tables;
    }

    private string? ResolveConnectionString()
    {
        return _config["SqlServer:ConnectionString"]
            ?? _config.GetConnectionString("DefaultConnection")
            ?? _config.GetConnectionString("SqlServer");
    }
}
