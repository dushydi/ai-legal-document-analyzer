namespace LegalDocumentAnalyzer.Api.Services
{
    public interface ITextExtractionService
    {
        Task<string> ExtractTextAsync(string filePath, string contentType);
    }
}