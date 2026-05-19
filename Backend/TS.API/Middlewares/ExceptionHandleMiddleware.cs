using System.Net;
using System.Text.Json;
using TS.API.Errors;
using TS.Domain.Shared.Exceptions;

namespace TS.API.Middlewares;

public class ExceptionHandleMiddleware(RequestDelegate next, ILogger<ExceptionHandleMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (NotEnoughRightsException notEnoughRightsException)
        {
            context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
            context.Response.ContentType = "application/json";

            var payload = new ErrorEnvelope(
                notEnoughRightsException.Code,
                notEnoughRightsException.Field,
                notEnoughRightsException.Message);
            await context.Response.WriteAsync(JsonSerializer.Serialize(new { error = payload }));
        }
        catch (NotFoundException notFoundException) {
            context.Response.StatusCode = (int)HttpStatusCode.NotFound;
            context.Response.ContentType = "application/json";

            var payload = new ErrorEnvelope(notFoundException.Code, notFoundException.Field, notFoundException.Message);
            await context.Response.WriteAsync(JsonSerializer.Serialize(new { error = payload }));
        }
        catch (ErrorException eex)
        {
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            context.Response.ContentType = "application/json";

            var payload = new ErrorEnvelope(code: eex.Code, eex.Field, eex.Message);
            await context.Response.WriteAsync(JsonSerializer.Serialize(new { error = payload }));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Непредвиденная ошибка при обработке запроса {Path}", context.Request.Path);
            
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";

            var payload = new ErrorEnvelope(code: "SERVER_ERROR", "", "");
            await context.Response.WriteAsync(JsonSerializer.Serialize(new { error = payload }));
        }
    }
}