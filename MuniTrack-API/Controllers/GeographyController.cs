using Application.Dtos;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MuniTrack_API.Controllers;

[ApiController]
[Route("api/geography")]
[Authorize(Policy = AuthorizationPolicies.MunicipalAccess)]
public class GeographyController : ControllerBase
{
    private readonly IGeographyService _geographyService;

    public GeographyController(IGeographyService geographyService)
    {
        _geographyService = geographyService;
    }

    [HttpGet("normalize-address")]
    public async Task<ActionResult<NormalizedAddressDto>> NormalizeAddress(
        [FromQuery] string address)
    {
        if (string.IsNullOrWhiteSpace(address))
        {
            return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]>
            {
                [nameof(address)] = ["La dirección es obligatoria."]
            }));
        }

        return Ok(await _geographyService.NormalizeAddressAsync(address));
    }
}
