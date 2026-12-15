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
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IConfiguration _config;

    public AuthController(IAuthService authService, IConfiguration config)
    {
        _authService = authService;
        _config = config;
    }

    [HttpPost("operators/login")]
    public async Task<ActionResult<AuthResponse>> LoginOperator(OperatorLoginRequest request)
    {
        var user = await _authService.ValidateOperatorAsync(request);
        if (user is null)
        {
            return Problem(title: "El legajo o la contraseña son incorrectos.",
                statusCode: StatusCodes.Status401Unauthorized);
        }

        // Paso 2: creamos el token para el operador.
        var securityPassword = new SymmetricSecurityKey(
            Encoding.ASCII.GetBytes(_config["Authentication:SecretForKey"]!));
        var credentials = new SigningCredentials(securityPassword, SecurityAlgorithms.HmacSha256);

        var claimsForToken = new List<Claim>();
        claimsForToken.Add(new Claim("sub", user.Id));
        claimsForToken.Add(new Claim("given_name", user.Name));
        claimsForToken.Add(new Claim("family_name", user.LastName));
        claimsForToken.Add(new Claim("role", user.Role.ToString()));

        var expiresAt = DateTime.UtcNow.AddMinutes(_config.GetValue<int>("Authentication:ExpirationMinutes"));
        var jwtSecurityToken = new JwtSecurityToken(
            _config["Authentication:Issuer"],
            _config["Authentication:Audience"],
            claimsForToken,
            DateTime.UtcNow,
            expiresAt,
            credentials);

        var tokenToReturn = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
        return Ok(new AuthResponse
        {
            AccessToken = tokenToReturn,
            ExpiresAt = expiresAt,
            MustChangePassword = user.MustChangePassword,
            User = new AuthUserDto
            {
                Id = user.Id,
                DisplayName = $"{user.Name} {user.LastName}",
                Role = user.Role
            }
        });
    }

    [HttpPost("citizens/login")]
    public async Task<ActionResult<AuthResponse>> LoginCitizen(CitizenLoginRequest request)
    {
        var user = await _authService.ValidateCitizenAsync(request);
        if (user is null)
        {
            return Problem(title: "El DNI o la contraseña son incorrectos.",
                statusCode: StatusCodes.Status401Unauthorized);
        }

        // Paso 2: creamos el token para el ciudadano.
        var securityPassword = new SymmetricSecurityKey(
            Encoding.ASCII.GetBytes(_config["Authentication:SecretForKey"]!));
        var credentials = new SigningCredentials(securityPassword, SecurityAlgorithms.HmacSha256);

        var claimsForToken = new List<Claim>();
        claimsForToken.Add(new Claim("sub", user.Id));
        claimsForToken.Add(new Claim("given_name", user.Name));
        claimsForToken.Add(new Claim("family_name", user.LastName));
        claimsForToken.Add(new Claim("role", user.Role.ToString()));

        var expiresAt = DateTime.UtcNow.AddMinutes(_config.GetValue<int>("Authentication:ExpirationMinutes"));
        var jwtSecurityToken = new JwtSecurityToken(
            _config["Authentication:Issuer"],
            _config["Authentication:Audience"],
            claimsForToken,
            DateTime.UtcNow,
            expiresAt,
            credentials);

        var tokenToReturn = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
        return Ok(new AuthResponse
        {
            AccessToken = tokenToReturn,
            ExpiresAt = expiresAt,
            MustChangePassword = user.MustChangePassword,
            User = new AuthUserDto
            {
                Id = user.Id,
                DisplayName = $"{user.Name} {user.LastName}",
                Role = user.Role
            }
        });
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
        var subject = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(subject, out var id)
            ? id
            : throw new UnauthorizedAccessException("El token no contiene un identificador válido.");
    }
}
