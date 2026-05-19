namespace TS.API.Options.AuthorizationOptions;

public class AuthorizationOptions
{
    public string IssuerUri {get; set;}
    
    public PolicyOptions RequireTsApiClaimPolicy {get; set;}
}