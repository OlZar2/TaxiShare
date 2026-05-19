using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using OpenIddict.Validation.AspNetCore;
using TS.API.Configurations.Authorization;
using TS.API.Configurations.Cors;
using TS.API.Configurations.DependencyInjection;
using TS.API.Configurations.OpenIdDict;
using TS.API.Configurations.Options;
using TS.API.Configurations.Redis;
using TS.API.Configurations.SignalR;
using TS.API.Configurations.Swagger;
using TS.API.Middlewares;
using TS.API.WebSocket.Hubs;
using TS.App;
using TS.ModerationQueue;
using TS.Notification;
using TS.NotificationsQueue;
using TS.Ollama;
using TS.Persistence;
using TS.Persistence.Context;
using TS.S3;
using TS.Telegram;
using TS.WebPush;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var env = builder.Environment;
services.ConfigureAppOptions(builder.Configuration);

services.AddControllers();

services
    .AddServices()
    .AddDatabase(builder.Configuration.GetConnectionString("DefaultConnection")!)
    .AddRedis(builder.Configuration)
    .AddApiServices()
    .AddS3()
    .AddNotification()
    .AddNotificationQueue()
    .AddTelegram()
    .AddWebPush()
    .AddOllama()
    .AddModerationQueue();

services.ConfigureSignalR();

services.AddAuthentication(options =>
    {
        options.DefaultScheme = OpenIddictValidationAspNetCoreDefaults.AuthenticationScheme;
    });

services.AddOpenIddictCore()
    .AddOpenIddictValidation(builder.Configuration);

services.AddOpenIdDictAuthorization(builder.Configuration);

services.AddSpaCors(builder.Configuration);

services.Configure<ForwardedHeadersOptions>(o =>
{
    o.ForwardedHeaders = ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedFor;
    o.KnownNetworks.Clear();
    o.KnownProxies.Clear();
});

services.ConfigureMySwagger(env);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    builder.Logging.AddConsole();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
}

app.UseCors("spa");

app.UseMiddleware<CookieAccessTokenMiddleware>();
app.UseMiddleware<ExceptionHandleMiddleware>();

app.MapControllers();
app.UseForwardedHeaders(new ForwardedHeadersOptions {
    ForwardedHeaders = ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedFor
});
app.UseMySwagger(env);
app.UseAuthentication();
app.UseAuthorization();
app.UseHttpsRedirection();
app.MapHub<NotificationsHub>("/hubs/notifications");

app.Run();