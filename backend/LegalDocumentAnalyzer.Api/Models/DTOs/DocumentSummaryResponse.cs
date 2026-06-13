namespace LegalDocumentAnalyzer.Api.Models.DTOs;

public class DocumentSummaryResponse
{
    public Guid DocumentId { get; set; }
    public string Summary { get; set; } = string.Empty;
}