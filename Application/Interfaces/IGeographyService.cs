using Application.Dtos;

namespace Application.Interfaces;

public interface IGeographyService
{
    Task<NormalizedAddressDto> NormalizeAddressAsync(string address);
}
