using System.Text.Json.Serialization;

namespace TS.IdentityServices.ExternalAPI.VK.Responses;

public class VkUser
{
    [JsonPropertyName("id")]
    public long Id { get; set; }

    [JsonPropertyName("first_name")]
    public string FirstName { get; set; }

    [JsonPropertyName("last_name")]
    public string LastName { get; set; }
    
    [JsonPropertyName("photo_100")]
    public string AvatarUrl { get; set; }
}