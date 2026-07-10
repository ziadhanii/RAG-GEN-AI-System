using System.Text;
using RagSystem.Models;

namespace RagSystem.Services;

public class RagSearchService : IRagSearchService
{
    private readonly IPineconeService _pineconeService;
    private readonly IAnswerGenerationService _answerGenerationService;

    public RagSearchService(IPineconeService pineconeService, IAnswerGenerationService answerGenerationService)
    {
        _pineconeService = pineconeService;
        _answerGenerationService = answerGenerationService;
    }

    public async Task<SearchPageVM> SearchAsync(string question, int topK = 5)
    {
        var results = await _pineconeService.QueryAsync(question, topK);

        var context = BuildContext(results);
        var answer = results.Count == 0
            ? "No relevant information was found in the indexed data."
            : await _answerGenerationService.GenerateAnswerAsync(question, context);

        return new SearchPageVM
        {
            Query = question,
            Answer = answer,
            Results = results
        };
    }

    private static string BuildContext(List<SearchResultVM> results)
    {
        var builder = new StringBuilder();

        for (int i = 0; i < results.Count; i++)
        {
            var item = results[i];
            builder.AppendLine($"Chunk {i + 1}: {item.Text}");
        }

        return builder.ToString();
    }
}
