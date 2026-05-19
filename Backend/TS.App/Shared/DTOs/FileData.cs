namespace TS.App.Shared.DTOs;

public record FileData
{
    public required byte[] Content { get; init; }
}