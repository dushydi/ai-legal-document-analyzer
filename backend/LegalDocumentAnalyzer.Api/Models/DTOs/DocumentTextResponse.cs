namespace LegalDocumentAnalyzer.Api.Models.DTOs;

public class DocumentTextResponse
{
    public Guid DocumentId { get; set; }

    public string OriginalFileName { get; set; } = string.Empty;

    public string Text { get; set; } = string.Empty;

    public int CharacterCount { get; set; }
}