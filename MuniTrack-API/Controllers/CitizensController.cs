using System.IdentityModel.Tokens.Jwt;
using Application.Dtos;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MuniTrack_API.Controllers;

[ApiController]
[Route("api/citizens")]
[Authorize]
public sealed class CitizensController(
    ICitizenService citizenService,
    IIncidenceService incidenceService) : ControllerBase
{
    [Authorize(Policy = AuthorizationPolicies.MunicipalAccess)]
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CitizenDto>>> GetAll() =>
        Ok(await citizenService.GetAllAsync());

    [Authorize(Policy = AuthorizationPolicies.MunicipalAccess)]
    [HttpGet("{dni:int}")]
    public async Task<ActionResult<CitizenDto>> GetByDni(int dni) =>
        Ok(await citizenService.GetByDniAsync(dni));

    [Authorize(Policy = AuthorizationPolicies.MunicipalAccess)]
    [HttpPost]
    public async Task<ActionResult<CreateCitizenResponse>> Create(
        CitizenRequest request)
    {
        var result = await citizenService.CreateAsync(request);
        return CreatedAtAction(nameof(GetByDni), new { dni = result.Citizen.Dni }, result);
    }

    [Authorize(Policy = AuthorizationPolicies.MunicipalAccess)]
    [HttpPut("{dni:int}")]
    public async Task<ActionResult<CitizenDto>> Update(
        int dni,
        UpdateCitizenRequest request) =>
        Ok(await citizenService.UpdateAsync(dni, request));

    [Authorize(Policy = AuthorizationPolicies.MunicipalAccess)]
    [HttpDelete("{dni:int}")]
    public async Task<IActionResult> Delete(int dni)
    {
        await citizenService.DeleteAsync(dni);
        return NoContent();
    }

    [Authorize(Policy = AuthorizationPolicies.MunicipalAccess)]
    [HttpPost("{dni:int}/reset-password")]
    public async Task<ActionResult<ResetPasswordResponse>> ResetPassword(
        int dni) =>
        Ok(await citizenService.ResetPasswordAsync(dni));

    [Authorize(Policy = AuthorizationPolicies.CitizenAccess)]
    [HttpGet("me")]
    public async Task<ActionResult<CitizenDto>> GetMe() =>
        Ok(await citizenService.GetByDniAsync(GetSubject()));

    [Authorize(Policy = AuthorizationPolicies.CitizenAccess)]
    [HttpGet("me/incidents")]
    public async Task<ActionResult<IReadOnlyList<IncidenceDto>>> GetMyIncidents() =>
        Ok(await incidenceService.GetForCitizenAsync(GetSubject()));

    [Authorize(Policy = AuthorizationPolicies.CitizenAccess)]
    [HttpGet("me/incidents/{id:int}")]
    public async Task<ActionResult<IncidenceDto>> GetMyIncident(
        int id) =>
        Ok(await incidenceService.GetForCitizenByIdAsync(GetSubject(), id));

    private int GetSubject()
    {
        var subject = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        return int.TryParse(subject, out var id)
            ? id
            : throw new UnauthorizedAccessException("El token no contiene un identificador válido.");
    }
}
