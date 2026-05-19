using TS.Domain.Shared.Abstractions;
using TS.Domain.Shared.Exceptions;
using TS.Domain.UserDomain.Enums;

namespace TS.Domain.UserDomain;

public class ExternalIdentityLink : Entity
{
    public ProviderType ProviderType { get; private set; }
    
    public string ProviderKey { get; private set; }
    
    public string? Link { get; private set; }

    private ExternalIdentityLink(ProviderType providerType, string providerKey, string? link = null)
    {
        ProviderType = providerType;
        ProviderKey = providerKey;
        Link = link;
    }

    public static ExternalIdentityLink Create(ProviderType providerType, string providerKey, string? link = null)
    {
        if(string.IsNullOrWhiteSpace(providerKey))
            throw new RequiredFieldException(nameof(ProviderKey));

        return new ExternalIdentityLink(providerType, providerKey, link);
    }
    
    //EF
    private ExternalIdentityLink(){}
}