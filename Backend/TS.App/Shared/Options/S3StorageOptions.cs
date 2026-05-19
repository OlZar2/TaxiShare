namespace TS.App.Shared.Options;

public class S3StorageOptions
{
    public required string ServiceURL { get; set; }
    public required string AccessKey { get; set; }
    public required string SecretKey { get; set; }
    public required string BucketName { get; set; }
    public required string Region { get; set; }
    public required string ImageBucketURL { get; set; }
    public string[] AllowedImageExtensions { get; set; } = [];
}