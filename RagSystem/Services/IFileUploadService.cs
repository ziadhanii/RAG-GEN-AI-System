using RagSystem.Models;

namespace RagSystem.Services;

public interface IFileUploadService
{
    Task UploadFileAsync(UploadFileVM model);
    Task<List<SearchResultVM>> SearchInFileAsync(string query);
}
