using LegalDocumentAnalyzer.Api.Models.DTOs;

namespace LegalDocumentAnalyzer.Api.Services;

public interface IAiExtractionService
{
    Task<AiExtractionResult> ExtractAsync(
        IReadOnlyList<string> chunks,
        CancellationToken cancellationToken = default);
}