using RagSystem.Helpers;
using RagSystem.Models;

namespace RagSystem.Services;

public class FileUploadService(IPineconeService pineconeService) : IFileUploadService
{
    private readonly IPineconeService _pineconeService = pineconeService;

    public async Task UploadFileAsync(UploadFileVM model)
    {
        if (model.File is null || model.File.Length == 0)
            throw new ArgumentException("Please upload a valid file");

        if (model.File.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
        {
            var chunks = DocumentChunckingHelper.ChunkPdf(model.File);

            await _pineconeService.UpsertChunksAsync(chunks);
        }
        else if (model.File.FileName.EndsWith(".docx", StringComparison.OrdinalIgnoreCase))
        {
            var chunks = DocumentChunckingHelper.ChunkDocx(model.File);
            await _pineconeService.UpsertChunksAsync(chunks);
        }
        else
        {
            throw new NotSupportedException("Only .pdf and .docx files are supported");
        }
    }

    public async Task<List<SearchResultVM>> SearchInFileAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            throw new ArgumentException("Please provide a valid search query.");

        return await _pineconeService.QueryAsync(query);
    }
}
