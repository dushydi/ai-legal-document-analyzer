namespace LegalDocumentAnalyzer.Api.Models.Entities;

public class Document
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string OriginalFileName { get; set; } = string.Empty;

    public string StoredFileName { get; set; } = string.Empty;

    public string FilePath { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public string FileType { get; set; } = string.Empty;

    public long FileSizeBytes { get; set; }

    public string ExtractedText { get; set; } = string.Empty;

    public string AiSummary { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public List<DocumentChunk> Chunks { get; set; } = new();

    public ExtractedEntity? ExtractedEntity { get; set; }

    public List<QuestionAnswer> QuestionAnswers { get; set; } = new();
}