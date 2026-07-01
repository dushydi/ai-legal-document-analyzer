using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace LegalDocumentAnalyzer.Api.Services;

public class AiQuestionAnswerService : IAiQuestionAnswerService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public AiQuestionAnswerService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<string> AnswerQuestionAsync(string question, List<string> relevantChunks)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            throw new ArgumentException("Question is required.", nameof(question));
        }

        if (relevantChunks == null || relevantChunks.Count == 0)
        {
            throw new ArgumentException("At least one relevant chunk is required.", nameof(relevantChunks));
        }

        var apiKey = _configuration["Gemini:ApiKey"];
        var model = _configuration["Gemini:Model"] ?? "gemini-2.5-flash";

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException("Gemini API key is missing in configuration.");
        }

        var context = string.Join(
            "\n\n--------------------\n\n",
            relevantChunks.Select((chunk, index) => $"Chunk {index + 1}:\n{chunk}")
        );

        var prompt = $"""
You are an AI legal document assistant.

Answer the user's question using ONLY the document context below.

Rules:
- Be accurate and concise.
- Do not invent facts.
- If the answer is not clearly stated in the context, say that it is not clearly stated.
- Use plain English.
- If useful, quote short phrases from the context.
- Return plain text only.

User question:
{question}

Document context:
{context}
""";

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

        var answer = parts[0].GetProperty("text").GetString();

        if (string.IsNullOrWhiteSpace(answer))
        {
            throw new Exception("Gemini returned an empty answer.");
        }

        return answer.Trim();
    }
}