using Microsoft.AspNetCore.HttpOverrides;
using TS.IdentityServer.Configurations.ApiServices;
using TS.IdentityServer.Configurations.Authentication;
using TS.IdentityServer.Configurations.Cors;
using TS.IdentityServer.Configurations.OpenIdDict;
using TS.IdentityServer.Configurations.Options;
using TS.IdentityServer.Middlewares;
using TS.IdentityServer.Seeders;
using TS.Persistence;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

var env = builder.Environment;

services.ConfigureApplicationOptions(builder.Configuration);

services.AddLocalCookieAuthentication();

services.AddControllersWithViews();

services
    .AddDatabase(builder.Configuration.GetConnectionString("DefaultConnection")!);

services
    .AddOpenIddictCore()
    .AddOpenIddictServer(builder.Configuration)
    .AddOpenIddictClient(builder.Configuration)
    .AddOpenIddictValidation();

services
    .AddSpaCors(builder.Configuration);

services
    .AddApiServices();

services.AddAuthorization();

services.Configure<ForwardedHeadersOptions>(o =>
{
    o.ForwardedHeaders = ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedFor;
    o.KnownNetworks.Clear();
    o.KnownProxies.Clear();
});

var app = builder.Build();

app.UseForwardedHeaders(); 

app.UseHttpsRedirection();
app.UseRouting();

app.UseCors("spa");
app.UseMiddleware<CookieAccessTokenMiddleware>();

app.UseExceptionHandler("/error");
app.UseStatusCodePagesWithReExecute("/error");

app.UseAuthentication();
app.UseAuthorization();


await app.SeedClientsScopesAsync(builder.Configuration);

app.MapControllers();

app.MapGet("/diag", (HttpContext ctx) =>
{
    var scheme = ctx.Request.Scheme;
    var xfp = ctx.Request.Headers["X-Forwarded-Proto"].ToString();
    return Results.Json(new { scheme, xfp });
});
app.UseStaticFiles();

app.Run();