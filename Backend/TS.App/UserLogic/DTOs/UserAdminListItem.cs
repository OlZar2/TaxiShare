namespace TS.App.UserLogic.DTOs;

public record UserAdminListItem
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public string? Surname { get; init; }
    public required bool IsBlocked { get; init; }
}