using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using TS.App.Interfaces.AI;
using TS.Ollama.Options;
using TS.Ollama.Services;

namespace TS.Ollama;

public static class DependencyInjection
{
    public static IServiceCollection AddOllama(this IServiceCollection services)
    {
        services.AddHttpClient<ICommentForRatingChecker, OllamaCommentForRatingChecker>((sp, client) =>
        {
            var options = sp.GetRequiredService<IOptions<OllamaOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(120);
        });

        return services;
    }
}