using Application.Dtos;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MuniTrack_API.Controllers;

[ApiController]
[Route("api/areas")]
[Authorize(Policy = AuthorizationPolicies.MunicipalAccess)]
public class AreasController : ControllerBase
{
    private readonly IAreaService _areaService; //guardamos la referencia al objeto

    public AreasController(IAreaService areaService)
    {
        _areaService = areaService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AreaDto>>> GetAll()
    {
        return Ok(await _areaService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AreaDto>> GetById(int id)
    {
        return Ok(await _areaService.GetByIdAsync(id));
    }

    [HttpPost]
    public async Task<ActionResult<AreaDto>> Create(AreaRequest request)
    {
        var result = await _areaService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<AreaDto>> Update(int id, AreaRequest request)
    {
        return Ok(await _areaService.UpdateAsync(id, request));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _areaService.DeleteAsync(id);
        return NoContent();
    }
}
