using TS.Domain.UserDomain.Enums;

namespace TS.Domain.UserDomain.Extensions;

public static class ProviderTypeExtensions
{
    public static string ToShowString(this ProviderType providerType) => providerType switch
    {
        ProviderType.Vk => "ВК",
        ProviderType.Telegram => "ТГ",
        _ => throw new ArgumentOutOfRangeException(nameof(providerType), providerType, null)
    };
}