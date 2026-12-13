using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Servicelogg.Api.Domain;

namespace Servicelogg.Api.Features.Auth;

public record LoginRequest([Required] string Email, [Required] string Password);
public record LoginResponse(string AccessToken, DateTime ExpiresAt);
public record MeResponse(string Id, string Namn, string Roll, int? FartygId, int? TerminalId, int? RuttId);

[ApiController]
[Route("api")]
public class AuthController(UserManager<AppUser> userManager, TokenIssuer tokenIssuer) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("auth/login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null || await userManager.IsLockedOutAsync(user))
        {
            return Unauthorized();
        }

        if (!await userManager.CheckPasswordAsync(user, request.Password))
        {
            await userManager.AccessFailedAsync(user);
            return Unauthorized();
        }

        await userManager.ResetAccessFailedCountAsync(user);
        var role = (await userManager.GetRolesAsync(user)).Single();
        var (token, expiresAt) = tokenIssuer.CreateToken(user, role);
        return Ok(new LoginResponse(token, expiresAt));
    }

    [HttpGet("me")]
    public ActionResult<MeResponse> Me()
    {
        return Ok(new MeResponse(
            User.FindFirstValue("sub")!,
            User.FindFirstValue("name")!,
            User.FindFirstValue("role")!,
            TillInt(User.FindFirstValue("fartyg")),
            TillInt(User.FindFirstValue("terminal")),
            TillInt(User.FindFirstValue("rutt"))));
    }

    private static int? TillInt(string? varde) => int.TryParse(varde, out var tal) ? tal : null;
}
