using System.IdentityModel.Tokens.Jwt;
using Application.Dtos;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MuniTrack_API.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IAuthService authService) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("operators/login")]
    public async Task<ActionResult<AuthResponse>> LoginOperator(
        OperatorLoginRequest request,
        CancellationToken cancellationToken) =>
        Ok(await authService.LoginOperatorAsync(request, cancellationToken));

    [AllowAnonymous]
    [HttpPost("citizens/login")]
    public async Task<ActionResult<AuthResponse>> LoginCitizen(
        CitizenLoginRequest request,
        CancellationToken cancellationToken) =>
        Ok(await authService.LoginCitizenAsync(request, cancellationToken));

    [Authorize(Policy = AuthorizationPolicies.CitizenAccess)]
    [HttpPost("citizens/change-password")]
    public async Task<IActionResult> ChangeCitizenPassword(
        ChangePasswordRequest request,
        CancellationToken cancellationToken)
    {
        await authService.ChangeCitizenPasswordAsync(GetSubject(), request, cancellationToken);
        return NoContent();
    }

    private int GetSubject()
    {
        var subject = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        return int.TryParse(subject, out var id)
            ? id
            : throw new UnauthorizedAccessException("El token no contiene un identificador válido.");
    }
}
