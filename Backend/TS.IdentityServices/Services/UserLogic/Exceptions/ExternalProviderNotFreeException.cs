using TS.Domain.UserDomain.Enums;

namespace TS.IdentityServices.Services.UserLogic.Exceptions;

public class ExternalProviderNotFreeException(
    ProviderType providerType,
    string providerKey) : Exception($"external provider {providerType} with key {providerKey} is not free") { }