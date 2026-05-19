namespace TS.IdentityServer.Controllers.ViewModels;

public sealed class OpenIddictErrorViewModel
{
    public string? Error { get; set; }
    public string? ErrorDescription { get; set; }
    public string? ErrorUri { get; set; }
}