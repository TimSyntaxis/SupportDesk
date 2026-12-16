using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using SupportDesk.Api.Data;
using SupportDesk.Api.Models;

namespace SupportDesk.Api.Controllers;

public sealed record LoginRequest(
    [Required, StringLength(100)] string Login,
    [Required, StringLength(128)] string Password);

public sealed record SessionProfile(int Id, string Login, string DisplayName, string Role);

[ApiController]
[Authorize]
[Route("api/session")]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class SessionController : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("csrf")]
    public ActionResult GetCsrfToken([FromServices] IAntiforgery antiforgery) =>
        Ok(new { token = antiforgery.GetAndStoreTokens(HttpContext).RequestToken });

    [AllowAnonymous]
    [EnableRateLimiting("login")]
    [HttpPost]
    public async Task<ActionResult<SessionProfile>> Login(
        LoginRequest request, [FromServices] AppDbContext db, [FromServices] IPasswordHasher<User> hasher,
        CancellationToken cancellationToken)
    {
        var login = request.Login.Trim();
        var user = await db.Users.AsNoTracking().SingleOrDefaultAsync(user => user.Login == login, cancellationToken);
        if (user?.PasswordHash is not { } hash ||
            hasher.VerifyHashedPassword(user, hash, request.Password) == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new { error = "Неверный логин или пароль." });
        }

        var identity = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString(CultureInfo.InvariantCulture)),
            new Claim(ClaimTypes.Name, user.Login),
            new Claim(ClaimTypes.GivenName, user.DisplayName),
            new Claim(ClaimTypes.Role, user.Role)
        ], CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(new ClaimsPrincipal(identity));
        return Ok(new SessionProfile(user.Id, user.Login, user.DisplayName, user.Role));
    }

    [HttpGet]
    public ActionResult<SessionProfile> GetSession() => Ok(new SessionProfile(
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!, CultureInfo.InvariantCulture),
        User.FindFirstValue(ClaimTypes.Name)!,
        User.FindFirstValue(ClaimTypes.GivenName)!,
        User.FindFirstValue(ClaimTypes.Role)!));

    [HttpDelete]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return NoContent();
    }
}
