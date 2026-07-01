using System.Globalization;
using System.Text.Json;
using LegalDocumentAnalyzer.Api.Data;
using LegalDocumentAnalyzer.Api.Models.DTOs;
using LegalDocumentAnalyzer.Api.Models.Entities;
using LegalDocumentAnalyzer.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LegalDocumentAnalyzer.Api.Controllers;

[ApiController]
[Route("api/documents")]
public class DocumentsController : ControllerBase
{
    private readonly DocumentService _documentService;
    private readonly AppDbContext _dbContext;
    private readonly IAiSummaryService _aiSummaryService;
    private readonly IAiQuestionAnswerService _aiQuestionAnswerService;
    private readonly IAiExtractionService _aiExtractionService;

    public DocumentsController(
        DocumentService documentService,
        AppDbContext dbContext,
        IAiSummaryService aiSummaryService,
        IAiQuestionAnswerService aiQuestionAnswerService,
        IAiExtractionService aiExtractionService)
    {
        _documentService = documentService;
        _dbContext = dbContext;
        _aiSummaryService = aiSummaryService;
        _aiQuestionAnswerService = aiQuestionAnswerService;
        _aiExtractionService = aiExtractionService;
    }

    [HttpGet]
    public async Task<IActionResult> GetDocuments(
        [FromQuery] string? status,
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.Documents
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
        {
            var normalizedStatus = status.Trim().ToLower();

            query = query.Where(document =>
                document.Status.ToLower() == normalizedStatus);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normalizedSearch = search.Trim().ToLower();

            query = query.Where(document =>
                document.OriginalFileName
                    .ToLower()
                    .Contains(normalizedSearch));
        }

        var documents = await query
            .OrderByDescending(document => document.CreatedAt)
            .Select(document => new DocumentListItemResponse
            {
                Id = document.Id,
                OriginalFileName = document.OriginalFileName,
                ContentType = document.ContentType,
                FileType = document.FileType,
                FileSizeBytes = document.FileSizeBytes,
                Status = document.Status,
                ChunkCount = document.Chunks.Count,
                CreatedAt = document.CreatedAt,
                UpdatedAt = document.UpdatedAt
            })
            .ToListAsync(cancellationToken);

        return Ok(documents);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetDocument(
        Guid id,
        CancellationToken cancellationToken)
    {
        var document = await _dbContext.Documents
            .AsNoTracking()
            .Include(item => item.ExtractedEntity)
            .FirstOrDefaultAsync(
                item => item.Id == id,
                cancellationToken);

        if (document == null)
        {
            return NotFound("Document not found.");
        }

        var chunkCount = await _dbContext.DocumentChunks
            .AsNoTracking()
            .CountAsync(
                chunk => chunk.DocumentId == id,
                cancellationToken);

        var questionCount = await _dbContext.QuestionAnswers
            .AsNoTracking()
            .CountAsync(
                questionAnswer => questionAnswer.DocumentId == id,
                cancellationToken);

        var response = new DocumentDetailsResponse
        {
            Id = document.Id,
            OriginalFileName = document.OriginalFileName,
            ContentType = document.ContentType,
            FileType = document.FileType,
            FileSizeBytes = document.FileSizeBytes,
            Status = document.Status,
            AiSummary = document.AiSummary,
            ExtractedTextLength = document.ExtractedText.Length,
            ChunkCount = chunkCount,
            QuestionCount = questionCount,
            CreatedAt = document.CreatedAt,
            UpdatedAt = document.UpdatedAt,
            ExtractedEntity = MapExtractedEntity(
                document.ExtractedEntity)
        };

        return Ok(response);
    }

    [HttpGet("{id:guid}/text")]
    public async Task<IActionResult> GetDocumentText(
        Guid id,
        CancellationToken cancellationToken)
    {
        var document = await _dbContext.Documents
            .AsNoTracking()
            .Where(item => item.Id == id)
            .Select(item => new
            {
                item.Id,
                item.OriginalFileName,
                item.ExtractedText
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (document == null)
        {
            return NotFound("Document not found.");
        }

        return Ok(new DocumentTextResponse
        {
            DocumentId = document.Id,
            OriginalFileName = document.OriginalFileName,
            Text = document.ExtractedText,
            CharacterCount = document.ExtractedText.Length
        });
    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile? file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("File is required.");
        }

        var document = await _documentService.SaveDocumentAsync(file);

        return Ok(new
        {
            document.Id,
            document.OriginalFileName,
            document.StoredFileName,
            document.ContentType,
            document.FileType,
            document.FileSizeBytes,
            document.Status,
            ExtractedTextLength = document.ExtractedText.Length,
            ChunkCount = document.Chunks.Count
        });
    }

    [HttpPost("{id:guid}/summarize")]
    public async Task<IActionResult> Summarize(
        Guid id,
        [FromBody] DocumentSummaryRequest? request)
    {
        var document = await _dbContext.Documents
            .FirstOrDefaultAsync(item => item.Id == id);

        if (document == null)
        {
            return NotFound("Document not found.");
        }

        if (string.IsNullOrWhiteSpace(document.ExtractedText))
        {
            return BadRequest(
                "This document has no extracted text to summarize.");
        }

        var chunks = await _dbContext.DocumentChunks
            .Where(chunk => chunk.DocumentId == id)
            .OrderBy(chunk => chunk.ChunkIndex)
            .Select(chunk => chunk.Content)
            .ToListAsync();

        if (chunks.Count == 0)
        {
            return BadRequest(
                "This document has no chunks available for summarization.");
        }

        var summary = await _aiSummaryService.SummarizeChunksAsync(
            chunks,
            request?.Instructions);

        document.AiSummary = summary;
        document.Status = "Summarized";
        document.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync();

        return Ok(new DocumentSummaryResponse
        {
            DocumentId = document.Id,
            Summary = summary
        });
    }

    [HttpPost("{id:guid}/extract")]
    public async Task<IActionResult> Extract(
        Guid id,
        CancellationToken cancellationToken)
    {
        var document = await _dbContext.Documents
            .FirstOrDefaultAsync(
                item => item.Id == id,
                cancellationToken);

        if (document == null)
        {
            return NotFound("Document not found.");
        }

        var chunks = await _dbContext.DocumentChunks
            .Where(chunk => chunk.DocumentId == id)
            .OrderBy(chunk => chunk.ChunkIndex)
            .Select(chunk => chunk.Content)
            .ToListAsync(cancellationToken);

        if (chunks.Count == 0)
        {
            return BadRequest(
                "This document has no chunks available for structured extraction.");
        }

        document.Status = "Processing";
        document.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        try
        {
            var result = await _aiExtractionService.ExtractAsync(
                chunks,
                cancellationToken);

            var parties = result.Parties ?? new List<string>();

            var extractedEntity = await _dbContext.ExtractedEntities
                .FirstOrDefaultAsync(
                    item => item.DocumentId == id,
                    cancellationToken);

            var currentTime = DateTime.UtcNow;

            if (extractedEntity == null)
            {
                extractedEntity = new ExtractedEntity
                {
                    DocumentId = document.Id,
                    CreatedAt = currentTime
                };

                _dbContext.ExtractedEntities.Add(extractedEntity);
            }

            extractedEntity.DocumentType = result.DocumentType;

            extractedEntity.Parties = parties.Count == 0
                ? null
                : string.Join("; ", parties);

            extractedEntity.EffectiveDate =
                ParseEffectiveDate(result.EffectiveDate);

            extractedEntity.GoverningLaw = result.GoverningLaw;

            extractedEntity.TerminationClause =
                result.TerminationClause;

            extractedEntity.ConfidentialityClause =
                result.ConfidentialityClause;

            extractedEntity.PaymentTerms = result.PaymentTerms;

            extractedEntity.RawJson =
                JsonSerializer.Serialize(result);

            extractedEntity.UpdatedAt = currentTime;

            document.Status = "Completed";
            document.UpdatedAt = currentTime;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return Ok(MapExtractedEntity(extractedEntity));
        }
        catch
        {
            document.Status = "Failed";
            document.UpdatedAt = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(
                CancellationToken.None);

            throw;
        }
    }

    [HttpPost("{id:guid}/ask")]
    public async Task<IActionResult> Ask(
        Guid id,
        [FromBody] DocumentQuestionRequest request)
    {
        if (request == null ||
            string.IsNullOrWhiteSpace(request.Question))
        {
            return BadRequest("Question is required.");
        }

        var documentExists = await _dbContext.Documents
            .AnyAsync(document => document.Id == id);

        if (!documentExists)
        {
            return NotFound("Document not found.");
        }

        var chunks = await _dbContext.DocumentChunks
            .Where(chunk => chunk.DocumentId == id)
            .OrderBy(chunk => chunk.ChunkIndex)
            .Select(chunk => new ChunkCandidate
            {
                ChunkIndex = chunk.ChunkIndex,
                Content = chunk.Content
            })
            .ToListAsync();

        if (chunks.Count == 0)
        {
            return BadRequest(
                "This document has no chunks available for question answering.");
        }

        var relevantChunks = GetRelevantChunks(
            request.Question,
            chunks,
            3);

        if (relevantChunks.Count == 0)
        {
            var noAnswerResponse = new DocumentQuestionResponse
            {
                DocumentId = id,
                Question = request.Question,
                Answer = "Not clearly stated in the document.",
                UsedChunkCount = 0,
                SourceChunks = new List<DocumentQuestionSourceChunkDto>()
            };

            await SaveQuestionAnswerAsync(noAnswerResponse);

            return Ok(noAnswerResponse);
        }

        var answer =
            await _aiQuestionAnswerService.AnswerQuestionAsync(
                request.Question,
                relevantChunks
                    .Select(chunk => chunk.Content)
                    .ToList());

        var sourceChunks = relevantChunks
            .Select(chunk => new DocumentQuestionSourceChunkDto
            {
                ChunkIndex = chunk.ChunkIndex,
                Preview = BuildChunkPreview(
                    chunk.Content,
                    200)
            })
            .ToList();

        var response = new DocumentQuestionResponse
        {
            DocumentId = id,
            Question = request.Question,
            Answer = answer,
            UsedChunkCount = relevantChunks.Count,
            SourceChunks = sourceChunks
        };

        await SaveQuestionAnswerAsync(response);

        return Ok(response);
    }

    [HttpGet("{id:guid}/questions")]
    public async Task<IActionResult> GetQuestionHistory(
        Guid id,
        CancellationToken cancellationToken)
    {
        var documentExists = await _dbContext.Documents
            .AsNoTracking()
            .AnyAsync(
                document => document.Id == id,
                cancellationToken);

        if (!documentExists)
        {
            return NotFound("Document not found.");
        }

        var questionAnswers = await _dbContext.QuestionAnswers
            .AsNoTracking()
            .Where(questionAnswer =>
                questionAnswer.DocumentId == id)
            .OrderByDescending(questionAnswer =>
                questionAnswer.CreatedAt)
            .ToListAsync(cancellationToken);

        var response = questionAnswers
            .Select(questionAnswer =>
                new DocumentQuestionHistoryResponse
                {
                    Id = questionAnswer.Id,
                    DocumentId = questionAnswer.DocumentId,
                    Question = questionAnswer.Question,
                    Answer = questionAnswer.Answer,
                    SourceSnippet =
                        questionAnswer.SourceSnippet,
                    SourceChunks = DeserializeSourceChunks(
                        questionAnswer.SourceChunksJson),
                    CreatedAt = questionAnswer.CreatedAt
                })
            .ToList();

        return Ok(response);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteDocument(
        Guid id,
        CancellationToken cancellationToken)
    {
        var document = await _dbContext.Documents
            .FirstOrDefaultAsync(
                item => item.Id == id,
                cancellationToken);

        if (document == null)
        {
            return NotFound("Document not found.");
        }

        var filePath = document.FilePath;

        _dbContext.Documents.Remove(document);

        await _dbContext.SaveChangesAsync(cancellationToken);

        var fileDeleted = true;
        string? warning = null;

        try
        {
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
        }
        catch
        {
            fileDeleted = false;

            warning =
                "The database record was deleted, but the stored file could not be removed.";
        }

        return Ok(new
        {
            Message = "Document deleted successfully.",
            FileDeleted = fileDeleted,
            Warning = warning
        });
    }

    private async Task SaveQuestionAnswerAsync(
        DocumentQuestionResponse response)
    {
        var sourceSnippet = response.SourceChunks
            .FirstOrDefault()
            ?.Preview;

        var questionAnswer = new QuestionAnswer
        {
            DocumentId = response.DocumentId,
            Question = response.Question,
            Answer = response.Answer,
            SourceSnippet = sourceSnippet,
            SourceChunksJson =
                JsonSerializer.Serialize(response.SourceChunks),
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.QuestionAnswers.Add(questionAnswer);

        await _dbContext.SaveChangesAsync();
    }

    private static DocumentExtractionResponse? MapExtractedEntity(
        ExtractedEntity? extractedEntity)
    {
        if (extractedEntity == null)
        {
            return null;
        }

        var parties = string.IsNullOrWhiteSpace(
            extractedEntity.Parties)
            ? new List<string>()
            : extractedEntity.Parties
                .Split(
                    ';',
                    StringSplitOptions.RemoveEmptyEntries |
                    StringSplitOptions.TrimEntries)
                .ToList();

        return new DocumentExtractionResponse
        {
            DocumentId = extractedEntity.DocumentId,
            DocumentType = extractedEntity.DocumentType,
            Parties = parties,
            EffectiveDate = extractedEntity.EffectiveDate,
            GoverningLaw = extractedEntity.GoverningLaw,
            TerminationClause =
                extractedEntity.TerminationClause,
            ConfidentialityClause =
                extractedEntity.ConfidentialityClause,
            PaymentTerms = extractedEntity.PaymentTerms
        };
    }

    private static List<DocumentQuestionSourceChunkDto>
        DeserializeSourceChunks(string? sourceChunksJson)
    {
        if (string.IsNullOrWhiteSpace(sourceChunksJson))
        {
            return new List<DocumentQuestionSourceChunkDto>();
        }

        try
        {
            return JsonSerializer.Deserialize<
                       List<DocumentQuestionSourceChunkDto>>(
                       sourceChunksJson)
                   ?? new List<DocumentQuestionSourceChunkDto>();
        }
        catch (JsonException)
        {
            return new List<DocumentQuestionSourceChunkDto>();
        }
    }

    private static DateOnly? ParseEffectiveDate(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var successful = DateOnly.TryParseExact(
            value.Trim(),
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var date);

        return successful ? date : null;
    }

    private static List<ChunkCandidate> GetRelevantChunks(
        string question,
        List<ChunkCandidate> chunks,
        int topK)
    {
        var questionWords = Tokenize(question);

        var requiredKeywords =
            GetRequiredKeywords(questionWords);

        return chunks
            .Select(chunk => new
            {
                Chunk = chunk,
                ChunkWords = Tokenize(chunk.Content)
            })
            .Where(item => PassesRequiredKeywordRule(
                requiredKeywords,
                item.ChunkWords))
            .Select(item => new
            {
                item.Chunk,
                Score = CalculateChunkScore(
                    questionWords,
                    item.ChunkWords)
            })
            .Where(item => item.Score >= 2)
            .OrderByDescending(item => item.Score)
            .ThenBy(item => item.Chunk.Content.Length)
            .Take(topK)
            .Select(item => item.Chunk)
            .ToList();
    }

    private static HashSet<string> GetRequiredKeywords(
        HashSet<string> questionWords)
    {
        var paymentKeywords = new HashSet<string>
        {
            "payment", "payments", "pay", "paid",
            "fee", "fees", "amount", "amounts",
            "price", "prices", "compensation",
            "invoice", "invoices", "cost", "costs"
        };

        var terminationKeywords = new HashSet<string>
        {
            "termination", "terminate", "terminated",
            "ending", "end", "cancel", "cancellation",
            "expire", "expiration"
        };

        var confidentialityKeywords = new HashSet<string>
        {
            "confidential", "confidentiality",
            "disclosure", "nda", "secret",
            "trade", "secrets"
        };

        if (questionWords.Overlaps(paymentKeywords))
        {
            return paymentKeywords;
        }

        if (questionWords.Overlaps(terminationKeywords))
        {
            return terminationKeywords;
        }

        if (questionWords.Overlaps(confidentialityKeywords))
        {
            return confidentialityKeywords;
        }

        return new HashSet<string>();
    }

    private static bool PassesRequiredKeywordRule(
        HashSet<string> requiredKeywords,
        HashSet<string> chunkWords)
    {
        return requiredKeywords.Count == 0 ||
               chunkWords.Overlaps(requiredKeywords);
    }

    private static int CalculateChunkScore(
        HashSet<string> questionWords,
        HashSet<string> chunkWords)
    {
        var score = chunkWords.Count(
            word => questionWords.Contains(word));

        var importantWords = new HashSet<string>
        {
            "payment", "payments", "pay", "paid",
            "fee", "fees", "price", "amount",
            "amounts", "compensation", "obligation",
            "obligations", "termination", "terminate",
            "confidentiality", "confidential",
            "liability", "penalty", "penalties",
            "date", "party", "parties"
        };

        foreach (var word in questionWords)
        {
            if (importantWords.Contains(word) &&
                chunkWords.Contains(word))
            {
                score += 2;
            }
        }

        return score;
    }

    private static string BuildChunkPreview(
        string content,
        int maxLength)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return string.Empty;
        }

        var cleaned = content
            .Replace("\r", " ")
            .Replace("\n", " ")
            .Trim();

        if (cleaned.Length <= maxLength)
        {
            return cleaned;
        }

        return cleaned[..maxLength].Trim() + "...";
    }

    private static HashSet<string> Tokenize(string text)
    {
        var stopWords = new HashSet<string>
        {
            "the", "a", "an", "and", "or", "but",
            "is", "are", "was", "were", "to", "of",
            "in", "on", "for", "with", "by", "at",
            "from", "this", "that", "these", "those",
            "what", "which", "who", "when", "where",
            "how", "does", "do", "did", "about",
            "under", "into", "be", "there", "any",
            "have", "has", "had"
        };

        var cleaned = new string(
            text.ToLowerInvariant()
                .Select(character =>
                    char.IsLetterOrDigit(character)
                        ? character
                        : ' ')
                .ToArray());

        return cleaned
            .Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries)
            .Where(word => !stopWords.Contains(word))
            .ToHashSet();
    }

    private class ChunkCandidate
    {
        public int ChunkIndex { get; set; }

        public string Content { get; set; } =
            string.Empty;
    }
}
