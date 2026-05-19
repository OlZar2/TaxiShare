using System.Text.Json.Serialization;

namespace TS.App.Shared.DTOs;

public class CommentRatingCheckResult
{
    [JsonPropertyName("isConsistent")]
    public bool IsConsistent { get; set; }
    
    [JsonPropertyName("reason")]
    public string? Reason { get; set; }
}