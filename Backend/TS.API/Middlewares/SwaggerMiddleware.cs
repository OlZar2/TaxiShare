namespace TS.API.Middlewares;

public static class SwaggerMiddleware
{
    public static WebApplication UseMySwagger(
        this WebApplication app,
        IWebHostEnvironment environment)
    {
        if (environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }
        
        return app;
    }
}