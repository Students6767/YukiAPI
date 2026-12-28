namespace ErrorDetectorAI.Services;
using ErrorDetectorAI.Models;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
public class ReviewService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public ReviewService(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

   public async Task<ReviewResult> AnalyzeAsync(
    string language,
    string code,
    string errorText)
{
    var apiKey = _configuration["Gemini:ApiKey"]
        ?? throw new InvalidOperationException("Ключ Gemini не задан");

    var input = JsonSerializer.Serialize(new
    {
        language,
        code,
        errorText
    });

    var requestBody = new
    {
        contents = new[]
        {
            new
            {
                parts = new[]
                {
                    new
                    {
                        text = """
                            Проанализируй ошибку в коде.
                            Верни JSON с полями:
                            cause — причина ошибки,
                            fixedCode — исправленный код,
                            severity — Low, Medium, High или Critical.
                            """ + "\nВходные данные:\n" + input
                    }
                }
            }
        },
        generationConfig = new
        {
            responseMimeType = "application/json"
        }
    };

    using var request = new HttpRequestMessage(
        HttpMethod.Post,
        "https://generativelanguage.googleapis.com/v1beta/models/gemini-3.5-flash-lite:generateContent");

    request.Headers.Add("x-goog-api-key", apiKey);
    request.Content = JsonContent.Create(requestBody);

    using var response = await _httpClient.SendAsync(request);

    if (!response.IsSuccessStatusCode)
    {
        var errorBody = await response.Content.ReadAsStringAsync();
        throw new HttpRequestException(
            $"Gemini API returned {(int)response.StatusCode} ({response.StatusCode}): {errorBody}",
            null,
            response.StatusCode);
    }

    var json = await response.Content.ReadAsStringAsync();

    using var document = JsonDocument.Parse(json);

    var text = document.RootElement
        .GetProperty("candidates")[0]
        .GetProperty("content")
        .GetProperty("parts")
        .EnumerateArray()
        .Last(part => part.TryGetProperty("text", out _) &&
            (!part.TryGetProperty("thought", out var thought) ||
            !thought.GetBoolean()))
        .GetProperty("text")
        .GetString();

    var options = new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true
    };

    options.Converters.Add(new JsonStringEnumConverter());

    var result = JsonSerializer.Deserialize<ReviewResult>(text!, options)
        ?? throw new InvalidOperationException("Пустой результат Gemini");

    return result;
}
}

