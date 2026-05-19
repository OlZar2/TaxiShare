using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TS.App.ImageLogic.Interfaces;

namespace TS.API.Controllers.ImageController;

[ApiController]
[Route("api/image")]
public class ImageController(IImageService imageService) : ControllerBase
{
    [HttpPost("upload")]
    [Authorize]
    public async Task<Guid> Upload(IFormFile file, CancellationToken ct)
    {
        await using var stream = file.OpenReadStream();
        
        return await imageService.UploadAsync(stream, ct);
    }
}