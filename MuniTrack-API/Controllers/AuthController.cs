using System.IdentityModel.Tokens.Jwt;
using Application.Dtos;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MuniTrack_API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [AllowAnonymous]
    [HttpPost("operators/login")]
    public async Task<ActionResult<AuthResponse>> LoginOperator(
        OperatorLoginRequest request)
    {
        var response = await _authService.LoginOperatorAsync(request);
        if (response is null)
        {
            return Problem(title: "El legajo o la contraseña son incorrectos.",
                statusCode: StatusCodes.Status401Unauthorized);
        }

        return Ok(response);
    }

    [AllowAnonymous]
    [HttpPost("citizens/login")]
    public async Task<ActionResult<AuthResponse>> LoginCitizen(
        CitizenLoginRequest request)
    {
        var response = await _authService.LoginCitizenAsync(request);
        if (response is null)
        {
            return Problem(title: "El DNI o la contraseña son incorrectos.",
                statusCode: StatusCodes.Status401Unauthorized);
        }

        return Ok(response);
    }

    [Authorize(Policy = AuthorizationPolicies.CitizenAccess)]
    [HttpPost("citizens/change-password")]
    public async Task<IActionResult> ChangeCitizenPassword(
        ChangePasswordRequest request)
    {
        await _authService.ChangeCitizenPasswordAsync(GetSubject(), request);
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
