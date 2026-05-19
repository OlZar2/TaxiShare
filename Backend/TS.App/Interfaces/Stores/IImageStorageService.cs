namespace TS.App.Interfaces.Stores;

public interface IImageStorageService
{
    Task UploadAsync(Stream stream, string storageKey, CancellationToken ct);
    Task DeleteAsync(string storageKey, CancellationToken ct);
}