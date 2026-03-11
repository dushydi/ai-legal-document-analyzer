using Microsoft.AspNetCore.Http;

namespace LegalDocumentAnalyzer.Api.Models.DTOs
{
    public class UploadDocumentRequest
    {
        public IFormFile File { get; set; }
    }
}