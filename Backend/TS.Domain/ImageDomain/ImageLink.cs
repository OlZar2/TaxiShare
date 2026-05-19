using TS.Domain.Shared.Abstractions;
using TS.Domain.Shared.Exceptions;

namespace TS.Domain.ImageDomain;

public class ImageLink : Entity
{
    public string StorageKey { get; private set; }
    
    public string ImageBucketURL { get; private set; }
    
    public string FullPath { get; private set; }

    private ImageLink(
        string storageKey,
        string imageBucketURL,
        string fullPath)
    {
        StorageKey = storageKey;
        ImageBucketURL = imageBucketURL;
        FullPath = fullPath;
    }

    public static ImageLink Create(string storageKey, string imageBucketURL)
    {
        if (string.IsNullOrEmpty(storageKey))
            throw new RequiredFieldException(nameof(StorageKey));
        
        var fullPath = imageBucketURL + "/" + storageKey;

        return new ImageLink(
            storageKey,
            imageBucketURL,
            fullPath);
    }
}