namespace LegalDocumentAnalyzer.Api.Models.Entities;

public class QuestionAnswer
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid DocumentId { get; set; }

    public Document Document { get; set; } = null!;

    public string Question { get; set; } = string.Empty;

    public string Answer { get; set; } = string.Empty;

    public string? SourceSnippet { get; set; }

    // Stores the full list of source chunk previews as JSON.
    public string? SourceChunksJson { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}