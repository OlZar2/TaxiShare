using Amazon.S3;
using Amazon.S3.Model;
using ImageMagick;
using Microsoft.Extensions.Options;
using TS.App.Interfaces.Stores;
using TS.App.Shared.Options;
using TS.S3.Dtos;
using TS.S3.Exceptions;

namespace TS.S3;

public class S3ImageStorageService(IAmazonS3 amazonS3, IOptions<S3StorageOptions> s3Options) : IImageStorageService
{
    private readonly string _bucketName = s3Options.Value.BucketName;
    private readonly HashSet<string> _allowedImageExtensions = new(
        s3Options.Value.AllowedImageExtensions,
        StringComparer.OrdinalIgnoreCase
    );

    public async Task UploadAsync(Stream stream, string storageKey, CancellationToken ct)
    {
        var imageCheckResult = CheckImage(stream);
        if (!_allowedImageExtensions.Contains(imageCheckResult.Ext))
            throw new ForbiddenFormatException();
        
        var request = new PutObjectRequest
        {
            BucketName = _bucketName,
            Key = storageKey,
            InputStream = stream,
            ContentType = imageCheckResult.Mime,
        };
        
        await amazonS3.PutObjectAsync(request, ct);
    }

    public async Task DeleteAsync(string storageKey, CancellationToken ct)
    {
        var request = new DeleteObjectRequest
        {
            BucketName = _bucketName,
            Key = storageKey
        };

        await amazonS3.DeleteObjectAsync(request, ct);
    }
    
    /// <summary>
    /// Метод для проверки является ли файл картинкой, чтобы избежать подделки расширения файла
    /// </summary>
    private ImageCheckResult CheckImage(Stream content)
    {
        if (content == null || content.Length == 0)
            throw new EmptyImageException();

        try
        {
            var info = new MagickImageInfo(content);
            var fmt = info.Format;
            var fi = MagickFormatInfo.Create(fmt);

            if (fi?.MimeType == null)
                throw new CorruptedImageException();

            var ext  = fmt.ToString().ToLowerInvariant();
            var mime = fi.MimeType;

            return new ImageCheckResult(ext, mime);
        }
        catch (MagickException magickCorruptImageErrorException)
        {
            throw new CorruptedImageException(magickCorruptImageErrorException);
        }
    }
}