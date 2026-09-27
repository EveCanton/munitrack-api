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
    public async Task<ActionResult<IReadOnlyList<OperatorDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await service.GetAllAsync(cancellationToken));

    [HttpGet("{legajo:int}")]
    public async Task<ActionResult<OperatorDto>> GetByLegajo(
        int legajo,
        CancellationToken cancellationToken) =>
        Ok(await service.GetByLegajoAsync(legajo, cancellationToken));

    [Authorize(Policy = AuthorizationPolicies.OperatorManagement)]
    [HttpPost]
    public async Task<ActionResult<OperatorDto>> Create(
        CreateOperatorRequest request,
        CancellationToken cancellationToken)
    {
        var result = await service.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetByLegajo), new { legajo = result.NLegajo }, result);
    }

    [Authorize(Policy = AuthorizationPolicies.OperatorManagement)]
    [HttpPut("{legajo:int}")]
    public async Task<ActionResult<OperatorDto>> Update(
        int legajo,
        UpdateOperatorRequest request,
        CancellationToken cancellationToken) =>
        Ok(await service.UpdateAsync(legajo, request, cancellationToken));

    [Authorize(Policy = AuthorizationPolicies.OperatorManagement)]
    [HttpDelete("{legajo:int}")]
    public async Task<IActionResult> Delete(int legajo, CancellationToken cancellationToken)
    {
        await service.DeleteAsync(legajo, cancellationToken);
        return NoContent();
    }
}
