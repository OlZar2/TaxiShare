using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using TS.Persistence.Context;

namespace TS.API.Controllers.Dev;

[ApiController]
[Route("api/dev")]
public class DevController(ApplicationDbContext context) : ControllerBase
{
    [HttpGet]
    [Route("login")]
    public IActionResult Login(string user)
    {
        if (string.IsNullOrEmpty(user))
            return BadRequest("username missing");


        var id = context.Users.Where(u => u.FullName.Name == user).Select(u => u.Id)
            .FirstOrDefault()
            .ToString();

        var claims = new List<Claim>{new Claim(ClaimTypes.Name, user), new Claim("sub", id)};
        
        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(claimsIdentity);

        SignIn(principal);
        return Ok($"Signed in as {user}");
    }
}