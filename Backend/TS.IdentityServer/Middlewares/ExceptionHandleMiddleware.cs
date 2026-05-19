using System.Net;
using TS.IdentityServices.Services.UserLogic.Exceptions;

namespace TS.IdentityServer.Middlewares;

public class ExceptionHandleMiddleware(RequestDelegate next, ILogger<ExceptionHandleMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ExternalProviderNotFreeException)
        {
            context.Response.Clear();
            context.Response.Redirect("/ExternalAuth/ProviderAlreadyUsed");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Непредвиденная ошибка при обработке запроса {Path}", context.Request.Path);
            
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        }
    }
}