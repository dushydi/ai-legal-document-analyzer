namespace LegalDocumentAnalyzer.Api.Models.DTOs;

public class DocumentQuestionHistoryResponse
{
    public Guid Id { get; set; }

    public Guid DocumentId { get; set; }

    public string Question { get; set; } = string.Empty;

    public string Answer { get; set; } = string.Empty;

    public string? SourceSnippet { get; set; }

    public List<DocumentQuestionSourceChunkDto> SourceChunks { get; set; } = new();

    public DateTime CreatedAt { get; set; }
}