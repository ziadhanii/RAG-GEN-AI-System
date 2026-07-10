# RagSystem

RagSystem is an ASP.NET Core MVC application for retrieval-augmented generation workflows. It supports file upload and search, SQL table ingestion, document chunking, vector embedding storage, and answer generation through external AI services.

## Features

- Upload files and process them into searchable chunks
- Search uploaded content through the application UI
- Ingest SQL Server tables and generate embeddings for retrieval
- Store vectors in Pinecone for semantic search
- Generate answers with Gemini-based response generation
- Use OpenAI embeddings for document representation

## Tech Stack

- .NET 10 / ASP.NET Core MVC
- SQL Server
- Pinecone
- OpenAI embeddings
- Gemini
- Entity Framework Core

## Prerequisites

- .NET 10 SDK
- SQL Server instance
- Pinecone account and index
- OpenAI API key
- Gemini API key

## Configuration

The app reads settings from `appsettings.json` and `appsettings.Development.json`.

Before sharing or committing changes, move sensitive values such as API keys and connection strings to user secrets or environment variables.

Key configuration sections include:

- `ConnectionStrings:DefaultConnection`
- `SqlServer:ConnectionString`
- `Pinecone:ApiKey`
- `Pinecone:IndexName`
- `OpenAI:ApiKey`
- `OpenAI:EmbeddingModel`
- `Gemini:ApiKey`

## Run Locally

From the solution root:

```bash
dotnet restore
dotnet run --project RagSystem/RagSystem.csproj
```

Then open the local URL shown in the terminal.

## Project Structure

- `Controllers/` MVC controllers for home, files, and data ingestion
- `Models/` view models used by the UI
- `Services/` file upload, embedding, search, ingestion, and AI integrations
- `Views/` Razor views for the web UI
- `wwwroot/` static assets

## Notes

- The repository should not track build outputs, IDE state, or local environment files.
- If you add new secrets locally, keep them out of source control.
