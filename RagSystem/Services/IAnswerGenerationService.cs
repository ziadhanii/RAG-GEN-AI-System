namespace RagSystem.Services;

public interface IAnswerGenerationService
{
    Task<string> GenerateAnswerAsync(string question, string context);
}
