namespace LegalDocumentAnalyzer.Api.Models.Entities;

public class DocumentChunk
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid DocumentId { get; set; }
    public Document Document { get; set; } = null!;

    public int ChunkIndex { get; set; }
    public string Content { get; set; } = string.Empty;
    public int CharacterCount { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}