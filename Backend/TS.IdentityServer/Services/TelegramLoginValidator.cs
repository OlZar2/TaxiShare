using System.Security.Cryptography;
using System.Text;
using TS.IdentityServer.Controllers.RequestModels;

namespace TS.IdentityServer.Services;

public static class TelegramLoginValidator
{
    public static bool Validate(TelegramLoginRM loginRM, string botToken)
    {
        if (string.IsNullOrWhiteSpace(loginRM.Hash)) return false;
        if (string.IsNullOrWhiteSpace(loginRM.AuthDate)) return false;
        
        var pairs = new SortedDictionary<string, string>(StringComparer.Ordinal)
        {
            ["auth_date"] = loginRM.AuthDate,
        };
        
        if (!string.IsNullOrWhiteSpace(loginRM.Id)) pairs["id"] = loginRM.Id;
        if (!string.IsNullOrWhiteSpace(loginRM.FirstName)) pairs["first_name"] = loginRM.FirstName;
        if (!string.IsNullOrWhiteSpace(loginRM.LastName)) pairs["last_name"] = loginRM.LastName;
        if (!string.IsNullOrWhiteSpace(loginRM.UserName)) pairs["username"] = loginRM.UserName;
        if (!string.IsNullOrWhiteSpace(loginRM.PhotoUrl)) pairs["photo_url"] = loginRM.PhotoUrl;

        var dataCheckString = string.Join("\n", pairs.Select(kv => $"{kv.Key}={kv.Value}"));
        
        var secretKey = SHA256.HashData(Encoding.UTF8.GetBytes(botToken));
        using var hmac = new HMACSHA256(secretKey);
        var computed = hmac.ComputeHash(Encoding.UTF8.GetBytes(dataCheckString));
        var computedHex = Convert.ToHexString(computed).ToLowerInvariant();
        var receivedHex = loginRM.Hash.Trim().ToLowerInvariant();

        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(computedHex),
            Encoding.UTF8.GetBytes(receivedHex));

    }
}