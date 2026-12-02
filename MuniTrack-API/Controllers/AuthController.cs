using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.Dtos;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace MuniTrack_API.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IAuthService authService, JwtSettings jwtSettings) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("operators/login")]
    public async Task<ActionResult<AuthResponse>> LoginOperator(
        OperatorLoginRequest request)
    {
        var account = await authService.ValidateOperatorAsync(request);
        if (account is null)
        {
            return Problem(title: "El legajo o la contraseña son incorrectos.",
                statusCode: StatusCodes.Status401Unauthorized);
        }

        return Ok(CreateAuthResponse(account));
    }

    [AllowAnonymous]
    [HttpPost("citizens/login")]
    public async Task<ActionResult<AuthResponse>> LoginCitizen(
        CitizenLoginRequest request)
    {
        var account = await authService.ValidateCitizenAsync(request);
        if (account is null)
        {
            return Problem(title: "El DNI o la contraseña son incorrectos.",
                statusCode: StatusCodes.Status401Unauthorized);
        }

        return Ok(CreateAuthResponse(account));
    }

    [Authorize(Policy = AuthorizationPolicies.CitizenAccess)]
    [HttpPost("citizens/change-password")]
    public async Task<IActionResult> ChangeCitizenPassword(
        ChangePasswordRequest request)
    {
        await authService.ChangeCitizenPasswordAsync(GetSubject(), request);
        return NoContent();
    }

    private AuthResponse CreateAuthResponse(AuthenticatedAccount account)
    {
        var now = DateTime.UtcNow;
        var expiresAt = now.AddMinutes(jwtSettings.ExpirationMinutes);
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretForKey));
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, account.Id),
            new Claim(JwtRegisteredClaimNames.GivenName, account.Name),
            new Claim(JwtRegisteredClaimNames.FamilyName, account.LastName),
            new Claim("role", account.Role.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            jwtSettings.Issuer,
            jwtSettings.Audience,
            claims,
            notBefore: now,
            expires: expiresAt,
            signingCredentials: new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256));

        var accessToken = new JwtSecurityTokenHandler().WriteToken(token);
        var user = new AuthUserDto(account.Id, $"{account.Name} {account.LastName}", account.Role);
        return new AuthResponse(accessToken, expiresAt, account.MustChangePassword, user);
    }

    private int GetSubject()
    {
        var subject = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        return int.TryParse(subject, out var id)
            ? id
            : throw new UnauthorizedAccessException("El token no contiene un identificador válido.");
    }
}
