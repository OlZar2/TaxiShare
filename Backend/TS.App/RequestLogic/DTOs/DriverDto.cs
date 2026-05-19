namespace TS.App.RequestLogic.DTOs;

public record DriverDto : RequestParticipantDto
{
    public string? CarModel { get; init; }
    public string? CarBrand { get; init; }
}