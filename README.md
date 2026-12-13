# RAG System — retrieval-augmented answers over documents and SQL data

An ASP.NET Core MVC app (.NET 10) that turns PDF/DOCX files and SQL Server tables into a searchable vector index, then answers questions with an LLM grounded only in the retrieved chunks.

## How it works

1. **Ingest** — upload a PDF or DOCX, or pick a SQL Server table to load (`FilesController`, `DataIngestController`).
2. **Chunk** — text is split into chunks: PDF/DOCX through `DocumentChunckingHelper`, table rows through `SqlIngestionService` with a configurable chunk size, upserted in batches.
3. **Embed** — each chunk is embedded with Gemini's `gemini-embedding-2` model (768 dimensions).
4. **Store** — chunks and vectors are upserted into a Pinecone index.
5. **Ask** — the question is embedded, the top-K matches (similarity ≥ 0.1) come back from Pinecone, and `GeminiAnswerGenerationService` (`gemini-1.5-flash`, temperature 0.2) answers using only that context. If nothing relevant is retrieved, it says it could not find enough information instead of guessing.

## Tech stack

- .NET 10 / ASP.NET Core MVC with Razor views
- SQL Server (`Microsoft.Data.SqlClient`) for table ingestion
- Pinecone for vector storage and similarity search
- Gemini for embeddings and answer generation

## Configuration

`appsettings.json` needs:

- `ConnectionStrings:DefaultConnection` — SQL Server
- `SqlServer:ConnectionString` and optional `SqlServer:Query`
- `Pinecone:ApiKey`, `Pinecone:IndexName`
- `Gemini:ApiKey`

Keep keys out of source control — use user secrets or environment variables.

## Run locally

```bash
dotnet restore
dotnet run --project RagSystem/RagSystem.csproj
```

Then open the local URL shown in the terminal.
