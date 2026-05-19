using Amazon.S3;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using TS.App.Interfaces.Stores;
using TS.App.Shared.Options;

namespace TS.S3;

public static class DependencyInjection
{
    public static IServiceCollection AddS3(this IServiceCollection services)
    {
        services.AddSingleton<IAmazonS3>(sp =>
        {
            var opts = sp.GetRequiredService<IOptions<S3StorageOptions>>().Value;

            var config = new AmazonS3Config
            {
                ServiceURL = opts.ServiceURL,
                ForcePathStyle = true,
                AuthenticationRegion = opts.Region
            };

            return new AmazonS3Client(
                opts.AccessKey,
                opts.SecretKey,
                config);
        });
        
        services.AddSingleton<IImageStorageService, S3ImageStorageService>();
        
        return services;
    }
}