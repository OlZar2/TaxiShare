using System.Text.Json;
using Microsoft.Extensions.Options;
using TS.IdentityServices.ExternalAPI.VK.Responses;
using TS.IdentityServices.Options;

namespace TS.IdentityServices.ExternalAPI.VK;

//TODO: сделать абстракцию
public class VkApiService(HttpClient httpClient, IOptions<VkAuthOptions> vkAuthOptions)
{
    private readonly VkAuthOptions _vkAuthOptions = vkAuthOptions.Value;

    public async Task<VkUser?> GetUserInfoAsync(string userId)
    {
        var url = "https://api.vk.ru/method/users.get" +
                  $"?user_ids={userId}" +
                  $"&fields=photo_100" +
                  $"&access_token={_vkAuthOptions.ApiToken}" +
                  "&v=5.199 HTTP/1.1" +
                  "&lang=ru";

        var response = await httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        var result = JsonSerializer.Deserialize<VkUserResponse>(json);

        return result?.Response.FirstOrDefault();
    }
}