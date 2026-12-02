using Application.Dtos;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MuniTrack_API.Controllers;

[ApiController]
[Route("api/areas")]
[Authorize(Policy = AuthorizationPolicies.MunicipalAccess)]
public sealed class AreasController(IAreaService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AreaDto>>> GetAll() =>
        Ok(await service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AreaDto>> GetById(int id) =>
        Ok(await service.GetByIdAsync(id));

    [HttpPost]
    public async Task<ActionResult<AreaDto>> Create(AreaRequest request)
    {
        var result = await service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<AreaDto>> Update(
        int id,
        AreaRequest request) =>
        Ok(await service.UpdateAsync(id, request));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await service.DeleteAsync(id);
        return NoContent();
    }
}
