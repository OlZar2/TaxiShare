using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;
using TS.API.Options;

namespace TS.API.WebSocket.Providers;

public class SignalRUserIdProvider(IOptions<ClaimOptions> claimOptions) : IUserIdProvider
{
    private readonly ClaimOptions _claimOptions = claimOptions.Value;
    
    public string? GetUserId(HubConnectionContext connection)
    {
        return connection.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
               ?? connection.User.FindFirst(_claimOptions.UserIdClaimName)?.Value;
    }
}