namespace LegalDocumentAnalyzer.Api.Services;

public interface IAiQuestionAnswerService
{
    Task<string> AnswerQuestionAsync(string question, List<string> relevantChunks);
}