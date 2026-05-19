namespace TS.WebPush.Options;

public class WebPushOptions
{
    public required string Subject { get; init; }
    public required string PublicKey { get; init; }
    public required string PrivateKey { get; init; }
}