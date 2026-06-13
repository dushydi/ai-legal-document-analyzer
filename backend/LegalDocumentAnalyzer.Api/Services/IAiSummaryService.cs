namespace LegalDocumentAnalyzer.Api.Services;

public interface IAiSummaryService
{
    Task<string> SummarizeAsync(string text, string? instructions = null);
    Task<string> SummarizeChunksAsync(List<string> chunks, string? instructions = null);
}