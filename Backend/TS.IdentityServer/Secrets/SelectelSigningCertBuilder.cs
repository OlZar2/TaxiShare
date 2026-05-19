using System.Security.Cryptography.X509Certificates;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using TS.IdentityServer.Options;

namespace TS.IdentityServer.Secrets;

public static class SelectelSigningCertBuilder
{
    private const string ApiBase = "https://cloud.api.selcloud.ru/secrets-manager/v1";
    
    public static async Task<X509Certificate2> BuildSigningCert(SecretsOptions secretsOptions)
    {
        var token = secretsOptions.Token;
        var certName = secretsOptions.SigningCertName;
        var passName = secretsOptions.SigningPassName;

        if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(certName))
            throw new InvalidOperationException("Secrets config is missing.");
        
        var pfxB64   = await SecretsManager.GetSecret(certName, token);
        var pfxBytes = DecodePfx(pfxB64);
        
        var pfxPassword = await SecretsManager.GetSecret(passName, token);

        var flags = X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.EphemeralKeySet;
        return new X509Certificate2(pfxBytes, pfxPassword, flags);
    }

    public static async Task<SymmetricSecurityKey> BuildEncryptionKey(SecretsOptions secretsOptions)
    {
        var token = secretsOptions.Token;
        var clientEncryptionKeyName = secretsOptions.ClientEncryptionKeyName;
        
        var keyText = await SecretsManager.GetSecret(clientEncryptionKeyName, token);
        var keyBytes = Convert.FromBase64String(keyText);
        return new SymmetricSecurityKey(keyBytes);
    }

    private static byte[] DecodePfx(string s) {
        var first = Convert.FromBase64String(s);
        return first;
    }
    
    private static string DecodePassword(string s)
    {
        var b = Convert.FromBase64String(s);
        return Encoding.UTF8.GetString(b);
    }
}