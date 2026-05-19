using Microsoft.AspNetCore;
using TS.IdentityServer.Controllers.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace TS.IdentityServer.Controllers;

public class ErrorController : Controller
{
    [Route("~/error")]
    public IActionResult Error()
    {
        var response = HttpContext.GetOpenIddictServerResponse()
                       ?? HttpContext.GetOpenIddictClientResponse();

        var model = new OpenIddictErrorViewModel
        {
            Error = response?.Error,
            ErrorDescription = response?.ErrorDescription,
            ErrorUri = response?.ErrorUri
        };

        return View("OpenIddictError", model);
    }
}