using Microsoft.AspNetCore.Mvc;

namespace TS.IdentityServer.Controllers.RequestModels;


public record TelegramLoginRM
{
    [FromQuery(Name = "id")]
    public required string Id { get; init; }

    [FromQuery(Name = "first_name")]
    public string? FirstName { get; init; }

    [FromQuery(Name = "last_name")]
    public string? LastName { get; init; }

    [FromQuery(Name = "username")]
    public string? UserName { get; init; }

    [FromQuery(Name = "photo_url")]
    public string? PhotoUrl { get; init; }

    [FromQuery(Name = "auth_date")]
    public required string AuthDate { get; init; }

    [FromQuery(Name = "hash")]
    public required string Hash { get; init; }
}