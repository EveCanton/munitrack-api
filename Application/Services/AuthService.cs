using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.Common;
using Application.Dtos;
using Application.Interfaces;
using Domain.Enum;
using Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Application.Services;

public class AuthService : IAuthService
{
    private readonly IOperatorRepository _operatorRepository;
    private readonly ICitizenRepository _citizenRepository;
    private readonly IConfiguration _configuration;

    public AuthService(
        IOperatorRepository operatorRepository,
        ICitizenRepository citizenRepository,
        IConfiguration configuration)
    {
        _operatorRepository = operatorRepository;
        _citizenRepository = citizenRepository;
        _configuration = configuration;
    }

    public async Task<AuthResponse?> LoginOperatorAsync(
        OperatorLoginRequest request)
    {
        var operatorEntity = await _operatorRepository.GetByLegajoAsync(request.NLegajo);
        if (operatorEntity is null || !BCrypt.Net.BCrypt.Verify(request.Password, operatorEntity.PasswordHash))
        {
            return null;
        }

        return CreateAuthResponse(operatorEntity.NLegajo.ToString(), operatorEntity.Name,
            operatorEntity.LastName, operatorEntity.Role, false);
    }

    public async Task<AuthResponse?> LoginCitizenAsync(
        CitizenLoginRequest request)
    {
        var citizen = await _citizenRepository.GetByDniAsync(request.Dni);
        if (citizen is null || !BCrypt.Net.BCrypt.Verify(request.Password, citizen.PasswordHash))
        {
            return null;
        }

        return CreateAuthResponse(citizen.DNI.ToString(), citizen.Name,
            citizen.LastName, Role.Citizen, citizen.MustChangePassword);
    }

    public async Task ChangeCitizenPasswordAsync(
        int citizenDni,
        ChangePasswordRequest request)
    {
        var citizen = await _citizenRepository.GetByDniAsync(citizenDni)
            ?? throw new NotFoundException("No se encontró el ciudadano autenticado.");

        if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, citizen.PasswordHash))
        {
            throw new ValidationException("La contraseña actual es incorrecta.");
        }

        if (BCrypt.Net.BCrypt.Verify(request.NewPassword, citizen.PasswordHash))
        {
            throw new ValidationException("La nueva contraseña debe ser diferente de la actual.");
        }

        citizen.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword, workFactor: 12);
        citizen.MustChangePassword = false;
        await _citizenRepository.SaveChangesAsync();
    }

    private AuthResponse CreateAuthResponse(
        string id, string name, string lastName, Role role, bool mustChangePassword)
    {
        var authentication = _configuration.GetSection("Authentication");
        var issuer = authentication["Issuer"]
            ?? throw new InvalidOperationException("Authentication:Issuer es obligatorio.");
        var audience = authentication["Audience"]
            ?? throw new InvalidOperationException("Authentication:Audience es obligatorio.");
        var secretForKey = authentication["SecretForKey"]
            ?? throw new InvalidOperationException("Authentication:SecretForKey es obligatorio.");
        var expirationMinutes = authentication.GetValue<int?>("ExpirationMinutes") ?? 60;
        var now = DateTime.UtcNow;
        var expiresAt = now.AddMinutes(expirationMinutes);
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretForKey));
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, id),
            new Claim(JwtRegisteredClaimNames.GivenName, name),
            new Claim(JwtRegisteredClaimNames.FamilyName, lastName),
            new Claim("role", role.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer,
            audience,
            claims,
            notBefore: now,
            expires: expiresAt,
            signingCredentials: new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256));

        return new AuthResponse
        {
            AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresAt = expiresAt,
            MustChangePassword = mustChangePassword,
            User = new AuthUserDto
            {
                Id = id,
                DisplayName = $"{name} {lastName}",
                Role = role
            }
        };
    }
}
