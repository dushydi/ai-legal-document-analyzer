namespace LegalDocumentAnalyzer.Api.Models.Entities
{
    public class Document
    {
        public int Id { get; set; }

        public string OriginalFileName { get; set; } = string.Empty;

        public string StoredFileName { get; set; } = string.Empty;

        public string FilePath { get; set; } = string.Empty;

        public string FileType { get; set; } = string.Empty;

        public long FileSizeBytes { get; set; }

        public string Status { get; set; } = "Uploaded";

        public string? ExtractedText { get; set; }

        public string? AiSummary { get; set; }

        public string? ErrorMessage { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}