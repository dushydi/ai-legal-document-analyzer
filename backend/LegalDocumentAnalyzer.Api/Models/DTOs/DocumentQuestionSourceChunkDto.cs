namespace LegalDocumentAnalyzer.Api.Models.DTOs;

public class DocumentQuestionSourceChunkDto
{
    public int ChunkIndex { get; set; }
    public string Preview { get; set; } = string.Empty;
}