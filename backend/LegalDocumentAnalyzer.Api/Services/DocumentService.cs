using LegalDocumentAnalyzer.Api.Data;
using LegalDocumentAnalyzer.Api.Models.Entities;

namespace LegalDocumentAnalyzer.Api.Services;

public class DocumentService
{
    private readonly AppDbContext _dbContext;
    private readonly IWebHostEnvironment _environment;
    private readonly ITextExtractionService _textExtractionService;
    private readonly ITextChunkingService _textChunkingService;

    public DocumentService(
        AppDbContext dbContext,
        IWebHostEnvironment environment,
        ITextExtractionService textExtractionService,
        ITextChunkingService textChunkingService)
    {
        _dbContext = dbContext;
        _environment = environment;
        _textExtractionService = textExtractionService;
        _textChunkingService = textChunkingService;
    }

    public async Task<Document> SaveDocumentAsync(IFormFile? file)
    {
        if (file == null || file.Length == 0)
        {
            throw new ArgumentException("File is required.", nameof(file));
        }

        var uploadsPath = Path.Combine(_environment.ContentRootPath, "uploads");

        if (!Directory.Exists(uploadsPath))
        {
            Directory.CreateDirectory(uploadsPath);
        }

        var storedFileName = $"{Guid.NewGuid()}_{file.FileName}";
        var filePath = Path.Combine(uploadsPath, storedFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        string extractedText;
        string status;

        try
        {
            extractedText = await _textExtractionService.ExtractTextAsync(filePath, file.ContentType);
            status = "TextExtracted";
        }
        catch
        {
            extractedText = string.Empty;
            status = "Uploaded";
        }

        var document = new Document
        {
            OriginalFileName = file.FileName,
            StoredFileName = storedFileName,
            FilePath = filePath,
            ContentType = file.ContentType,
            FileType = Path.GetExtension(file.FileName),
            FileSizeBytes = file.Length,
            ExtractedText = extractedText,
            Status = status,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        if (!string.IsNullOrWhiteSpace(extractedText))
        {
            var chunks = _textChunkingService.ChunkText(extractedText);

            for (int i = 0; i < chunks.Count; i++)
            {
                document.Chunks.Add(new DocumentChunk
                {
                    DocumentId = document.Id,
                    ChunkIndex = i,
                    Content = chunks[i],
                    CharacterCount = chunks[i].Length,
                    CreatedAt = DateTime.UtcNow
                });
            }
        }

        _dbContext.Documents.Add(document);
        await _dbContext.SaveChangesAsync();

        return document;
    }
}