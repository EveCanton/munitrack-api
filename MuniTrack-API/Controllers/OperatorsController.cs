using Application.Dtos;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MuniTrack_API.Controllers;

[ApiController]
[Route("api/operators")]
[Authorize(Policy = AuthorizationPolicies.MunicipalAccess)]
public class OperatorsController : ControllerBase
{
    private readonly IOperatorService _operatorService;

    public OperatorsController(IOperatorService operatorService)
    {
        _operatorService = operatorService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OperatorDto>>> GetAll()
    {
        return Ok(await _operatorService.GetAllAsync());
    }

    [HttpGet("{legajo:int}")]
    public async Task<ActionResult<OperatorDto>> GetByLegajo(int legajo)
    {
        return Ok(await _operatorService.GetByLegajoAsync(legajo));
    }

    [Authorize(Policy = AuthorizationPolicies.OperatorManagement)]
    [HttpPost]
    public async Task<ActionResult<OperatorDto>> Create(
        CreateOperatorRequest request)
    {
        var result = await _operatorService.CreateAsync(request);
        return CreatedAtAction(nameof(GetByLegajo), new { legajo = result.NLegajo }, result);
    }

    [Authorize(Policy = AuthorizationPolicies.OperatorManagement)]
    [HttpPut("{legajo:int}")]
    public async Task<ActionResult<OperatorDto>> Update(int legajo, UpdateOperatorRequest request)
    {
        return Ok(await _operatorService.UpdateAsync(legajo, request));
    }

    [Authorize(Policy = AuthorizationPolicies.OperatorManagement)]
    [HttpDelete("{legajo:int}")]
    public async Task<IActionResult> Delete(int legajo)
    {
        await _operatorService.DeleteAsync(legajo);
        return NoContent();
    }
}
