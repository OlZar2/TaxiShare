using System.Text.Json.Serialization;

namespace TS.IdentityServices.ExternalAPI.VK.Responses;

public class VkUserResponse
{
    [JsonPropertyName("response")]
    public List<VkUser> Response { get; set; }
}