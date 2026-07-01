using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using LegalDocumentAnalyzer.Api.Models.DTOs;

namespace LegalDocumentAnalyzer.Api.Services;

public class AiExtractionService : IAiExtractionService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public AiExtractionService(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<AiExtractionResult> ExtractAsync(
        IReadOnlyList<string> chunks,
        CancellationToken cancellationToken = default)
    {
        if (chunks == null || chunks.Count == 0)
        {
            throw new ArgumentException(
                "At least one document chunk is required.",
                nameof(chunks));
        }

        var validChunks = chunks
            .Where(chunk => !string.IsNullOrWhiteSpace(chunk))
            .ToList();

        if (validChunks.Count == 0)
        {
            throw new ArgumentException(
                "The supplied document chunks do not contain readable text.",
                nameof(chunks));
        }

        var apiKey = _configuration["Gemini:ApiKey"];
        var model = _configuration["Gemini:Model"] ?? "gemini-2.5-flash";

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException(
                "Gemini API key is missing from configuration.");
        }

        var documentText = BuildDocumentText(validChunks);
        var prompt = BuildExtractionPrompt(documentText);
        var responseSchema = BuildResponseSchema();

        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    role = "user",
                    parts = new[]
                    {
                        new
                        {
                            text = prompt
                        }
                    }
                }
            },
            generationConfig = new
            {
                responseMimeType = "application/json",
                responseJsonSchema = responseSchema,
                temperature = 0.1,
                maxOutputTokens = 2048
            }
        };

        var requestJson = JsonSerializer.Serialize(requestBody);

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={apiKey}");

        request.Headers.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));

        request.Content = new StringContent(
            requestJson,
            Encoding.UTF8,
            "application/json");

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken);

        var responseContent = await response.Content.ReadAsStringAsync(
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                $"Gemini extraction request failed with status " +
                $"{(int)response.StatusCode} ({response.StatusCode}). " +
                $"Response: {responseContent}");
        }

        var extractedJson = ReadGeneratedText(responseContent);

        var extractionResult = JsonSerializer.Deserialize<AiExtractionResult>(
            extractedJson,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        if (extractionResult == null)
        {
            throw new InvalidOperationException(
                "Gemini returned an extraction result that could not be parsed.");
        }

        extractionResult.Parties ??= new List<string>();

        return extractionResult;
    }

    private static string BuildDocumentText(IReadOnlyList<string> chunks)
    {
        var textBuilder = new StringBuilder();

        for (var index = 0; index < chunks.Count; index++)
        {
            textBuilder.AppendLine($"--- Document section {index + 1} ---");
            textBuilder.AppendLine(chunks[index]);
            textBuilder.AppendLine();
        }

        return textBuilder.ToString();
    }

    private static string BuildExtractionPrompt(string documentText)
    {
        return $"""
You are an AI legal document analysis assistant.

Extract factual information from the supplied legal document.

Rules:
- Use only information explicitly present in the document.
- Do not invent or assume missing information.
- Do not provide legal advice.
- Return null for a missing single-value field.
- Return an empty array when no parties can be identified.
- Return effectiveDate in YYYY-MM-DD format when clearly stated.
- Parties should contain names or clearly defined party roles.
- Keep clause fields concise while preserving their legal meaning.
- Payment terms must be null if the document contains no payment requirements.
- Governing law must be null if no jurisdiction or governing law is clearly stated.

Document:
{documentText}
""";
    }

    private static Dictionary<string, object> BuildResponseSchema()
    {
        return new Dictionary<string, object>
        {
            ["type"] = "object",

            ["properties"] = new Dictionary<string, object>
            {
                ["documentType"] = NullableStringSchema(
                    "The legal document type, such as NDA, lease agreement, employment agreement, or service agreement."),

                ["parties"] = new Dictionary<string, object>
                {
                    ["type"] = "array",
                    ["description"] =
                        "Names or clearly identified roles of the parties in the document.",
                    ["items"] = new Dictionary<string, object>
                    {
                        ["type"] = "string"
                    }
                },

                ["effectiveDate"] = new Dictionary<string, object>
                {
                    ["type"] = new[] { "string", "null" },
                    ["format"] = "date",
                    ["description"] =
                        "The effective date in YYYY-MM-DD format, or null when absent."
                },

                ["governingLaw"] = NullableStringSchema(
                    "The governing law or jurisdiction, or null when absent."),

                ["terminationClause"] = NullableStringSchema(
                    "The termination clause or termination conditions, or null when absent."),

                ["confidentialityClause"] = NullableStringSchema(
                    "The confidentiality or non-disclosure clause, or null when absent."),

                ["paymentTerms"] = NullableStringSchema(
                    "Payment obligations, fees, amounts, payment dates, or null when absent.")
            },

            ["required"] = new[]
            {
                "documentType",
                "parties",
                "effectiveDate",
                "governingLaw",
                "terminationClause",
                "confidentialityClause",
                "paymentTerms"
            },

            ["additionalProperties"] = false
        };
    }

    private static Dictionary<string, object> NullableStringSchema(
        string description)
    {
        return new Dictionary<string, object>
        {
            ["type"] = new[] { "string", "null" },
            ["description"] = description
        };
    }

    private static string ReadGeneratedText(string responseContent)
    {
        using var responseDocument = JsonDocument.Parse(responseContent);

        var root = responseDocument.RootElement;

        if (!root.TryGetProperty("candidates", out var candidates) ||
            candidates.ValueKind != JsonValueKind.Array ||
            candidates.GetArrayLength() == 0)
        {
            throw new InvalidOperationException(
                "Gemini returned no extraction candidates.");
        }

        var firstCandidate = candidates[0];

        if (!firstCandidate.TryGetProperty("content", out var content))
        {
            throw new InvalidOperationException(
                "Gemini extraction response does not contain content.");
        }

        if (!content.TryGetProperty("parts", out var parts) ||
            parts.ValueKind != JsonValueKind.Array ||
            parts.GetArrayLength() == 0)
        {
            throw new InvalidOperationException(
                "Gemini extraction response does not contain text parts.");
        }

        var generatedTextBuilder = new StringBuilder();

        foreach (var part in parts.EnumerateArray())
        {
            if (part.TryGetProperty("text", out var textElement))
            {
                var text = textElement.GetString();

                if (!string.IsNullOrWhiteSpace(text))
                {
                    generatedTextBuilder.Append(text);
                }
            }
        }

        var generatedText = generatedTextBuilder.ToString().Trim();

        if (string.IsNullOrWhiteSpace(generatedText))
        {
            throw new InvalidOperationException(
                "Gemini returned an empty structured extraction response.");
        }

        return generatedText;
    }
}