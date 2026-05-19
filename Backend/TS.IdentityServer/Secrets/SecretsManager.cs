using System.Text;
using System.Text.Json;

namespace TS.IdentityServer.Secrets;

public static class SecretsManager
{
    private const string ApiBase = "https://cloud.api.selcloud.ru/secrets-manager/v1";
    
    private static string GetValueString(JsonElement root)
    {
        if (root.TryGetProperty("value", out var v))
            return v.GetString()!;

        if (root.TryGetProperty("version", out var ver) && ver.TryGetProperty("value", out var vv))
            return vv.GetString()!;

        throw new KeyNotFoundException("Neither 'value' nor 'version.value' found in secret response.");
    }
    
    public static async Task<string> GetSecret(string secretName, string token)
    {
        using var http = new HttpClient();
        http.DefaultRequestHeaders.Add("X-Auth-Token", token);
        using var doc1 = await http.GetFromJsonAsync<JsonDocument>($"{ApiBase}/{secretName}")
                         ?? throw new InvalidOperationException($"Secret '{secretName}' not found");
        
        var secretB64 = GetValueString(doc1.RootElement);
        var secret = DecodeValue(secretB64);
        return secret;
    }
    
    private static string DecodeValue(string s)
    {
        var b = Convert.FromBase64String(s);
        return Encoding.UTF8.GetString(b);
    }
}