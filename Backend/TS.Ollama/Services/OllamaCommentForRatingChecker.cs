using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TS.App.Interfaces.AI;
using TS.App.Shared.DTOs;
using TS.Ollama.DTOs;
using TS.Ollama.Options;

namespace TS.Ollama.Services;

public class OllamaCommentForRatingChecker(
    HttpClient httpClient,
    IOptions<OllamaOptions> ollamaOptions,
    ILogger<OllamaCommentForRatingChecker> logger
    ) : ICommentForRatingChecker
{
    private readonly OllamaOptions _ollamaOptions = ollamaOptions.Value;
    
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };
    
    public async Task<CommentRatingCheckResult> IsCommentEqualsBadRating(string? comment, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(comment))
        {
            return new CommentRatingCheckResult
            {
                IsConsistent = false,
                Reason = "Причина не указана"
            };
        }

        var prompt = string.Format(_ollamaOptions.RatingCheckPrompt, comment);
        
        var requestBody = new
        {
            model = _ollamaOptions.Model,
            stream = false,
            format = "json",
            messages = new[]
            {
                new
                {
                    role = "user",
                    content = prompt
                }
            }
        };
        
        using var response = await httpClient.PostAsJsonAsync("/api/chat", requestBody, ct);

        var raw = await response.Content.ReadAsStringAsync(ct);
        
        if (!response.IsSuccessStatusCode)
        {
            logger.LogError("Ollama request failed. Status={ResponseStatusCode}, Body={Raw}", (int)response.StatusCode, raw);
            return new CommentRatingCheckResult
            {
                IsConsistent = true
            };
        }
        
        var ollamaResponse = JsonSerializer.Deserialize<OllamaChatResponse>(raw, JsonOptions)
                             ?? throw new InvalidOperationException("Failed to deserialize Ollama wrapper response.");
        
        if (ollamaResponse.Message is null || string.IsNullOrWhiteSpace(ollamaResponse.Message.Content))
            throw new InvalidOperationException("Ollama returned empty content.");
        
        try
        {
            var result = JsonSerializer.Deserialize<CommentRatingCheckResult>(
                ollamaResponse.Message.Content,
                JsonOptions);

            if (result is null)
                throw new InvalidOperationException("Model returned empty JSON.");

            return result;
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException(
                $"Model returned invalid JSON: {ollamaResponse.Message.Content}", ex);
        }
    }
}