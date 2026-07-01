namespace LegalDocumentAnalyzer.Api.Models.DTOs;

public class DocumentQuestionResponse
{
    public Guid DocumentId { get; set; }
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
    public int UsedChunkCount { get; set; }
    public List<DocumentQuestionSourceChunkDto> SourceChunks { get; set; } = new();
}