using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using AI.API.Models;

namespace AI.API.Services;

public class GroqService : IGroqService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly string _apiKey;
    private readonly string _baseUrl;
    private readonly string _model;
    private readonly ILogger<GroqService> _logger;

    public GroqService(IHttpClientFactory httpClientFactory, IConfiguration configuration, ILogger<GroqService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _apiKey   = configuration["Groq:ApiKey"]  ?? throw new InvalidOperationException("Groq:ApiKey is not configured");
        _baseUrl  = configuration["Groq:BaseUrl"] ?? "https://api.groq.com/openai/v1";
        _model    = configuration["Groq:Model"]   ?? "llama-3.3-70b-versatile";
        _logger   = logger;
    }

    public async Task<string> ChatAsync(List<ChatMessage> messages, string systemPrompt)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("Groq");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);

            var groqMessages = new List<object>
            {
                new { role = "system", content = systemPrompt }
            };

            foreach (var msg in messages)
            {
                groqMessages.Add(new { role = msg.Role.ToLower(), content = msg.Content });
            }

            var requestBody = new
            {
                model       = _model,
                messages    = groqMessages,
                temperature = 0.7,
                max_tokens  = 1024
            };

            var json    = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync($"{_baseUrl}/chat/completions", content);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Groq API error {StatusCode}: {Body}", response.StatusCode, responseBody);
                return $"AI service error: {response.StatusCode}. Please try again.";
            }

            using var doc = JsonDocument.Parse(responseBody);
            return doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? "No response from AI.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Groq API call failed");
            return "AI service is temporarily unavailable. Please try again later.";
        }
    }
}
