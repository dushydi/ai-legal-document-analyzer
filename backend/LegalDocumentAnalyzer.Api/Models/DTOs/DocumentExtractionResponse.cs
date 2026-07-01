namespace LegalDocumentAnalyzer.Api.Models.DTOs;

public class DocumentExtractionResponse
{
    public Guid DocumentId { get; set; }

    public string? DocumentType { get; set; }

    public List<string> Parties { get; set; } = new();

    public DateOnly? EffectiveDate { get; set; }

    public string? GoverningLaw { get; set; }

    public string? TerminationClause { get; set; }

    public string? ConfidentialityClause { get; set; }

    public string? PaymentTerms { get; set; }
}