namespace TS.IdentityServer.Options;

public class SecretsOptions
{
    public string Token { get; init; }
    
    public string SigningCertName { get; init; }
    
    public string SigningPassName { get; init; }
    
    public string ClientEncryptionKeyName { get; init; }
    
    public string VkApiTokenName { get; init; }
    
    public string VkClientIdName { get; init; }
    
    public string VkClientSecretName { get; init; }
    
    public string JweEncryptionKeyName { get; init; }
}