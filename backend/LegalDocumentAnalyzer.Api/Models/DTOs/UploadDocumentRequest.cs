using Microsoft.AspNetCore.Http;

namespace LegalDocumentAnalyzer.Api.Models.DTOs
{
    public class UploadDocumentRequest
    {
        public required IFormFile File { get; set; }
    }
}