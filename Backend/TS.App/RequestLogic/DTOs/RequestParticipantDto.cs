using TS.Domain.RequestDomain.Enums;

namespace TS.App.RequestLogic.DTOs;

public record RequestParticipantDto
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public required string? Surname { get; init; }
    public string? VkLink { get; init; }
    public string? TgLink { get; init; }
    public required string? AvatarUrl { get; init; }
    public required CarSeat? CarSeat { get; init; }
    public double? Rating { get; init; }
    public int? RateByCurrentUser { get; init; }
}