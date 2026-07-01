namespace LegalDocumentAnalyzer.Api.Models.DTOs;

public class AiExtractionResult
{
    public string? DocumentType { get; set; }

    public List<string> Parties { get; set; } = new();

    // Gemini returns the date in YYYY-MM-DD format.
    // We will convert this to DateOnly when saving it to the database.
    public string? EffectiveDate { get; set; }

    public string? GoverningLaw { get; set; }

    public string? TerminationClause { get; set; }

    public string? ConfidentialityClause { get; set; }

    public string? PaymentTerms { get; set; }
}