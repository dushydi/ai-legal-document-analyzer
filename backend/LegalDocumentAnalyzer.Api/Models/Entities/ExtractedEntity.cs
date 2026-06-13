namespace LegalDocumentAnalyzer.Api.Models.Entities;

public class ExtractedEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid DocumentId { get; set; }
    public Document Document { get; set; } = null!;

    public string? DocumentType { get; set; }

    // For the MVP, parties will be stored as a semicolon-separated string.
    public string? Parties { get; set; }

    public DateOnly? EffectiveDate { get; set; }

    public string? GoverningLaw { get; set; }
    public string? TerminationClause { get; set; }
    public string? ConfidentialityClause { get; set; }
    public string? PaymentTerms { get; set; }

    // Keeps the complete Gemini JSON result for debugging and future fields.
    public string? RawJson { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}