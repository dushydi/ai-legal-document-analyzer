using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace LegalDocumentAnalyzer.Api.Services;

public class AiSummaryService : IAiSummaryService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public AiSummaryService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<string> SummarizeAsync(string text, string? instructions = null)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("Text is required for summarization.", nameof(text));
        }

        var apiKey = _configuration["Gemini:ApiKey"];
        var model = _configuration["Gemini:Model"] ?? "gemini-2.5-flash";

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException("Gemini API key is missing in configuration.");
        }

        var prompt = BuildPrompt(text, instructions);

        var requestBody = new
        {
            contents = new object[]
            {
                new
                {
                    parts = new object[]
                    {
                        new
                        {
                            text = prompt
                        }
                    }
                }
            }
        };

        var json = JsonSerializer.Serialize(requestBody);

        var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={apiKey}"
        );

        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.SendAsync(request);
        var responseContent = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception($"Gemini API call failed: {response.StatusCode} - {responseContent}");
        }

        using var document = JsonDocument.Parse(responseContent);
        var root = document.RootElement;

        if (!root.TryGetProperty("candidates", out var candidates) || candidates.GetArrayLength() == 0)
        {
            throw new Exception("Gemini returned no candidates.");
        }

        var firstCandidate = candidates[0];

        if (!firstCandidate.TryGetProperty("content", out var content))
        {
            throw new Exception("Gemini response content is missing.");
        }

        if (!content.TryGetProperty("parts", out var parts) || parts.GetArrayLength() == 0)
        {
            throw new Exception("Gemini response parts are missing.");
        }

        var summary = parts[0].GetProperty("text").GetString();

        if (string.IsNullOrWhiteSpace(summary))
        {
            throw new Exception("Gemini returned an empty summary.");
        }

        return summary.Trim();
    }

    public async Task<string> SummarizeChunksAsync(List<string> chunks, string? instructions = null)
    {
        if (chunks == null || chunks.Count == 0)
        {
            throw new ArgumentException("At least one chunk is required.", nameof(chunks));
        }

        // 🔥 Batch size (VERY IMPORTANT)
        int batchSize = 3;

        var batchSummaries = new List<string>();

        for (int i = 0; i < chunks.Count; i += batchSize)
        {
            var batch = chunks.Skip(i).Take(batchSize).ToList();

            var combinedBatchText = string.Join("\n\n---\n\n", batch);

            var batchPrompt = string.IsNullOrWhiteSpace(instructions)
                ? "Summarize these sections of a legal document. Focus on obligations, risks, parties, dates, and key clauses."
                : instructions;

            var summary = await SummarizeAsync(combinedBatchText, batchPrompt);

            batchSummaries.Add($"Batch {(i / batchSize) + 1} Summary:\n{summary}");

            // 🔥 IMPORTANT: delay to avoid rate limit
            await Task.Delay(3000);
        }

        var finalCombined = string.Join("\n\n", batchSummaries);

        // Final summary
        return await SummarizeAsync(
            finalCombined,
            """
            Create a final structured summary from these summaries.

            Include:
            - Parties involved
            - Key obligations
            - Important dates
            - Risks
            - Termination clauses
            - Payment terms

            Keep it clear and professional.
            """
        );
    }

    private static string BuildPrompt(string text, string? instructions)
    {
        var finalInstructions = string.IsNullOrWhiteSpace(instructions)
            ? "Summarize this legal document in clear plain English. Focus on key obligations, important dates, parties, risks, and notable clauses."
            : instructions.Trim();

        return $"""
You are an AI legal document assistant.

Task:
{finalInstructions}

Rules:
- Be concise but complete.
- Use simple, professional language.
- If the text appears incomplete, say so.
- Do not invent facts.
- Return plain text only.

Document text:
{text}
""";
    }
}