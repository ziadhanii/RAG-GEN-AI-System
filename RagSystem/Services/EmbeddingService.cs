using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace RagSystem.Services;

public class OpenAiEmbeddingService : IEmbeddingService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public OpenAiEmbeddingService(
        HttpClient httpClient,
        IConfiguration config)
    {
        _httpClient = httpClient;
        _apiKey = config["Gemini:ApiKey"]!;
    }

    public async Task<float[]> GetEmbeddingAsync(string text)
    {
        var url =
            $"https://generativelanguage.googleapis.com/v1beta/models/gemini-embedding-2:embedContent?key={_apiKey}";

        var body = new
        {
            model = "models/gemini-embedding-2",
            content = new
            {
                parts = new[]
                {
                    new
                    {
                        text = $"title: none | text: {text}"
                    }
                }
            },
            outputDimensionality = 768
        };

        var request = new HttpRequestMessage(HttpMethod.Post, url);

        request.Content = new StringContent(
            JsonSerializer.Serialize(body),
            Encoding.UTF8,
            "application/json");

        var response = await _httpClient.SendAsync(request);

        var json = await response.Content.ReadAsStringAsync();

        Console.WriteLine(json);

        response.EnsureSuccessStatusCode();

        var doc = JsonDocument.Parse(json);

        return doc.RootElement
            .GetProperty("embedding")
            .GetProperty("values")
            .EnumerateArray()
            .Select(x => x.GetSingle())
            .ToArray();
    }
}
