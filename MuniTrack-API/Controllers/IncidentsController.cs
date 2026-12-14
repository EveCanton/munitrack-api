using Application.Dtos;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MuniTrack_API.Controllers;

[ApiController]
[Route("api/incidents")]
[Authorize(Policy = AuthorizationPolicies.MunicipalAccess)]
public class IncidentsController : ControllerBase
{
    private readonly IIncidenceService _incidenceService;

    public IncidentsController(IIncidenceService incidenceService)
    {
        _incidenceService = incidenceService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<IncidenceDto>>> GetAll()
    {
        return Ok(await _incidenceService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<IncidenceDto>> GetById(int id)
    {
        return Ok(await _incidenceService.GetByIdAsync(id));
    }

    [HttpPost]
    public async Task<ActionResult<IncidenceDto>> Create(
        CreateIncidenceRequest request)
    {
        var result = await _incidenceService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<IncidenceDto>> Update(int id, UpdateIncidenceRequest request)
    {
        return Ok(await _incidenceService.UpdateAsync(id, request));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _incidenceService.DeleteAsync(id);
        return NoContent();
    }
}
