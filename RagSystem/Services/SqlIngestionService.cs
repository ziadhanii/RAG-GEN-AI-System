using System.Text;
using Microsoft.Data.SqlClient;
using RagSystem.Helpers;

namespace RagSystem.Services;

public class SqlIngestionService : ISqlIngestionService
{
    private readonly IConfiguration _config;
    private readonly IPineconeService _pineconeService;

    public SqlIngestionService(IConfiguration config, IPineconeService pineconeService)
    {
        _config = config;
        _pineconeService = pineconeService;
    }

    public async Task<(int rowsProcessed, int chunksUpserted)> IngestAsync(string? query = null, int chunkSize = 500)
    {
        var connectionString = ResolveConnectionString();
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("SqlServer:ConnectionString is not configured.");

        query ??= _config["SqlServer:Query"];
        if (string.IsNullOrWhiteSpace(query))
            throw new InvalidOperationException("No SQL query provided (parameter or SqlServer:Query config).");

        var totalRows = 0;
        var totalChunks = 0;
        var batch = new List<(string id, string text)>();
        const int batchSize = 100;

        await using var conn = new SqlConnection(connectionString);
        await conn.OpenAsync();

        await using var cmd = new SqlCommand(query, conn);
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            totalRows++;

            // Try to find a text-like column. Prefer first string column.
            string? text = null;

            for (int i = 0; i < reader.FieldCount; i++)
            {
                if (reader.GetFieldType(i) == typeof(string))
                {
                    text = reader.IsDBNull(i) ? null : reader.GetString(i);
                    break;
                }
            }

            if (string.IsNullOrWhiteSpace(text))
                continue;

            var chunks = DocumentChunckingHelper.ChunkText(text, chunkSize);

            foreach (var (id, chunkText) in chunks)
            {
                // create stable-ish id using row and chunk index
                var chunkId = $"sql-row-{totalRows}-{id}";
                batch.Add((chunkId, chunkText));
                totalChunks++;

                if (batch.Count >= batchSize)
                {
                    await _pineconeService.UpsertChunksAsync(batch);
                    batch.Clear();
                }
            }
        }

        if (batch.Count > 0)
        {
            await _pineconeService.UpsertChunksAsync(batch);
            batch.Clear();
        }

        return (totalRows, totalChunks);
    }

    public async Task<(int rowsProcessed, int chunksUpserted)> IngestTableAsync(string tableName, int chunkSize = 500)
    {
        if (string.IsNullOrWhiteSpace(tableName))
            throw new ArgumentException("tableName is required", nameof(tableName));

        // Allow schema-qualified names like [schema].[table] or schema.table
        var parts = tableName.Split('.', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        string schema, table;
        if (parts.Length == 1)
        {
            schema = "dbo";
            table = parts[0];
        }
        else
        {
            schema = parts[0];
            table = parts[1];
        }

        // Build safe quoted name
        string qualified = $"{QuoteIdentifier(schema)}.{QuoteIdentifier(table)}";

        var query = $"SELECT * FROM {qualified}";

        var totalRows = 0;
        var totalChunks = 0;
        var batch = new List<(string id, string text)>();
        const int batchSize = 100;

        var connectionString = ResolveConnectionString();
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("SqlServer:ConnectionString is not configured.");

        await using var conn = new SqlConnection(connectionString);
        await conn.OpenAsync();

        await using var cmd = new SqlCommand(query, conn);
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            totalRows++;

            var text = ConvertRowToReadableText(reader);
            if (string.IsNullOrWhiteSpace(text))
                continue;

            var chunks = DocumentChunckingHelper.ChunkText(text, chunkSize);

            foreach (var (id, chunkText) in chunks)
            {
                var chunkId = $"{QuoteIdentifier(table)}-row-{totalRows}-{id}";
                batch.Add((chunkId, chunkText));
                totalChunks++;

                if (batch.Count >= batchSize)
                {
                    await _pineconeService.UpsertChunksAsync(batch);
                    batch.Clear();
                }
            }
        }

        if (batch.Count > 0)
        {
            await _pineconeService.UpsertChunksAsync(batch);
            batch.Clear();
        }

        return (totalRows, totalChunks);
    }

    private static string QuoteIdentifier(string name)
    {
        if (name.StartsWith("[") && name.EndsWith("]"))
            return name;
        return $"[{name.Replace("]", "]]")}]";
    }

    private string? ResolveConnectionString()
    {
        return _config["SqlServer:ConnectionString"]
            ?? _config.GetConnectionString("DefaultConnection")
            ?? _config.GetConnectionString("SqlServer");
    }

    private static string ConvertRowToReadableText(SqlDataReader reader)
    {
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        for (int i = 0; i < reader.FieldCount; i++)
        {
            var colName = reader.GetName(i);
            if (reader.IsDBNull(i))
                continue;

            var val = reader.GetValue(i)?.ToString();
            if (val is null) continue;
            values[colName] = val;
        }

        var firstName = GetFirstValue(values, "St_Fname", "FirstName", "FName", "Name");
        var lastName = GetFirstValue(values, "St_Lname", "LastName", "LName");
        var address = GetFirstValue(values, "St_Address", "Address", "City", "Location");
        var age = GetFirstValue(values, "St_Age", "Age");
        var departmentId = GetFirstValue(values, "Dept_Id", "DepartmentId", "DeptId");

        if (!string.IsNullOrWhiteSpace(firstName) || !string.IsNullOrWhiteSpace(lastName))
        {
            var fullName = string.Join(" ", new[] { firstName, lastName }.Where(x => !string.IsNullOrWhiteSpace(x)));
            var sentenceBuilder = new StringBuilder();
            sentenceBuilder.Append($"Student {fullName}");

            if (!string.IsNullOrWhiteSpace(address))
                sentenceBuilder.Append($" lives in {address}");

            if (!string.IsNullOrWhiteSpace(age))
                sentenceBuilder.Append($" and is {age} years old");

            sentenceBuilder.Append('.');

            if (!string.IsNullOrWhiteSpace(departmentId))
                sentenceBuilder.Append($" Their department ID is {departmentId}.");

            return sentenceBuilder.ToString();
        }

        var generic = new List<string>();
        foreach (var item in values)
        {
            generic.Add($"{HumanizeColumnName(item.Key)} is {item.Value}");
        }

        if (generic.Count > 0)
            return string.Join(". ", generic) + ".";

        return string.Empty;
    }

    private static string? GetFirstValue(Dictionary<string, string> values, params string[] keys)
    {
        foreach (var key in keys)
        {
            if (values.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value))
                return value;
        }

        return null;
    }

    private static string HumanizeColumnName(string columnName)
    {
        var builder = new StringBuilder();

        for (int i = 0; i < columnName.Length; i++)
        {
            var ch = columnName[i];
            if (i > 0 && (char.IsUpper(ch) || ch == '_' || ch == '-'))
                builder.Append(' ');

            if (ch == '_' || ch == '-')
                continue;

            builder.Append(ch);
        }

        return builder.ToString();
    }
}
