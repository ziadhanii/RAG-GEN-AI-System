using RagSystem.Models;

namespace RagSystem.Services;

public interface IRagSearchService
{
    Task<SearchPageVM> SearchAsync(string question, int topK = 5);
}
