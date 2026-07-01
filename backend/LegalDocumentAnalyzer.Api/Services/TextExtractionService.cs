using System.Text;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using UglyToad.PdfPig;

namespace LegalDocumentAnalyzer.Api.Services
{
    public class TextExtractionService : ITextExtractionService
    {
        public async Task<string> ExtractTextAsync(string filePath, string contentType)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("File path is required.", nameof(filePath));
            }

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("File not found.", filePath);
            }

            return await Task.Run(() =>
            {
                var normalizedContentType = contentType.ToLowerInvariant();
                var extension = Path.GetExtension(filePath).ToLowerInvariant();

                if (normalizedContentType == "application/pdf" || extension == ".pdf")
                {
                    return ExtractFromPdf(filePath);
                }

                if (normalizedContentType == "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
                    || extension == ".docx")
                {
                    return ExtractFromDocx(filePath);
                }

                throw new NotSupportedException(
                    $"Unsupported file type. Content-Type: '{contentType}', Extension: '{extension}'");
            });
        }

        private string ExtractFromPdf(string filePath)
        {
            var textBuilder = new StringBuilder();

            using (var document = PdfDocument.Open(filePath))
            {
                foreach (var page in document.GetPages())
                {
                    textBuilder.AppendLine(page.Text);
                    textBuilder.AppendLine();
                }
            }

            var extractedText = textBuilder.ToString().Trim();

            if (string.IsNullOrWhiteSpace(extractedText))
            {
                throw new InvalidOperationException("No readable text was found in the PDF.");
            }

            return extractedText;
        }

        private string ExtractFromDocx(string filePath)
        {
            var textBuilder = new StringBuilder();

            using (var wordDocument = WordprocessingDocument.Open(filePath, false))
            {
                var body = wordDocument.MainDocumentPart?.Document?.Body;

                if (body == null)
                {
                    throw new InvalidOperationException("DOCX body content could not be read.");
                }

                foreach (var paragraph in body.Descendants<Paragraph>())
                {
                    var paragraphText = paragraph.InnerText?.Trim();

                    if (!string.IsNullOrWhiteSpace(paragraphText))
                    {
                        textBuilder.AppendLine(paragraphText);
                    }
                }
            }

            var extractedText = textBuilder.ToString().Trim();

            if (string.IsNullOrWhiteSpace(extractedText))
            {
                throw new InvalidOperationException("No readable text was found in the DOCX file.");
            }

            return extractedText;
        }
    }
}