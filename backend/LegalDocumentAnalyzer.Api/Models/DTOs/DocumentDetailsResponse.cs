namespace LegalDocumentAnalyzer.Api.Models.DTOs;

public class DocumentDetailsResponse
{
    public Guid Id { get; set; }

    public string OriginalFileName { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public string FileType { get; set; } = string.Empty;

    public long FileSizeBytes { get; set; }

    public string Status { get; set; } = string.Empty;

    public string AiSummary { get; set; } = string.Empty;

    public int ExtractedTextLength { get; set; }

    public int ChunkCount { get; set; }

    public int QuestionCount { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DocumentExtractionResponse? ExtractedEntity { get; set; }
}