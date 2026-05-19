using Microsoft.Extensions.Options;
using TS.App.ImageLogic.Interfaces;
using TS.App.Interfaces.Repositories;
using TS.App.Interfaces.Stores;
using TS.App.Shared.Options;
using TS.Domain.ImageDomain;

namespace TS.App.ImageLogic.Implementations;

public class ImageService(
    IImageStorageService imageStorageService,
    IImageRepository imageRepository,
    IOptions<S3StorageOptions> s3StorageOptions) : IImageService
{
    private readonly S3StorageOptions _s3StorageOptions = s3StorageOptions.Value;
    
    public async Task<Guid> UploadAsync(Stream stream, CancellationToken ct)
    {
        var storageKey = Guid.NewGuid().ToString();
        var image = ImageLink.Create(storageKey, _s3StorageOptions.ImageBucketURL);
        
        await imageStorageService.UploadAsync(stream, storageKey, ct);
        await imageRepository.CreateAsync(image, ct);
        
        return image.Id;
    }
}