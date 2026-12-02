using Application.Dtos;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MuniTrack_API.Controllers;

[ApiController]
[Route("api/operators")]
[Authorize(Policy = AuthorizationPolicies.MunicipalAccess)]
public sealed class OperatorsController(IOperatorService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OperatorDto>>> GetAll() =>
        Ok(await service.GetAllAsync());

    [HttpGet("{legajo:int}")]
    public async Task<ActionResult<OperatorDto>> GetByLegajo(
        int legajo) =>
        Ok(await service.GetByLegajoAsync(legajo));

    [Authorize(Policy = AuthorizationPolicies.OperatorManagement)]
    [HttpPost]
    public async Task<ActionResult<OperatorDto>> Create(
        CreateOperatorRequest request)
    {
        var result = await service.CreateAsync(request);
        return CreatedAtAction(nameof(GetByLegajo), new { legajo = result.NLegajo }, result);
    }

    [Authorize(Policy = AuthorizationPolicies.OperatorManagement)]
    [HttpPut("{legajo:int}")]
    public async Task<ActionResult<OperatorDto>> Update(
        int legajo,
        UpdateOperatorRequest request) =>
        Ok(await service.UpdateAsync(legajo, request));

    [Authorize(Policy = AuthorizationPolicies.OperatorManagement)]
    [HttpDelete("{legajo:int}")]
    public async Task<IActionResult> Delete(int legajo)
    {
        await service.DeleteAsync(legajo);
        return NoContent();
    }
}
