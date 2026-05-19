using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace TS.API.WebSocket.Hubs;

[Authorize]
public class NotificationsHub : Hub { }