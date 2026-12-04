using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Application.Common;
using Application.Dtos;
using Application.Interfaces;
using Polly.CircuitBreaker;

namespace Infrastructure.ExternalServices;

public sealed class GeorefClient(HttpClient httpClient) : IGeographyService
{
    public async Task<NormalizedAddressDto> NormalizeAddressAsync(
        string address)
    {
        var requestUri =
            $"direcciones?direccion={Uri.EscapeDataString(address.Trim())}" +
            "&provincia=Santa%20Fe&localidad_censal=Granadero%20Baigorria&max=1";

        try
        {
            using var response = await httpClient.GetAsync(requestUri);
            if (!response.IsSuccessStatusCode)
            {
                throw new ExternalServiceException(
                    $"Georef respondió con el código {(int)response.StatusCode}.");
            }

            var payload = await response.Content.ReadFromJsonAsync<GeorefResponse>();
            var result = payload?.Direcciones?.FirstOrDefault()
                ?? throw new NotFoundException("No se encontró una dirección coincidente.");

            return new NormalizedAddressDto(
                address.Trim(),
                string.IsNullOrWhiteSpace(result.Nomenclatura) ? address.Trim() : result.Nomenclatura,
                result.Provincia?.Nombre ?? "Santa Fe",
                result.Municipio?.Nombre ?? "Granadero Baigorria",
                result.Localidad?.Nombre ?? "Granadero Baigorria",
                result.Ubicacion?.Lat,
                result.Ubicacion?.Lon,
                true);
        }
        catch (NotFoundException)
        {
            throw;
        }
        catch (OperationCanceledException)
        {
            throw new ExternalServiceException("Georef no respondió dentro del tiempo esperado.");
        }
        catch (HttpRequestException exception)
        {
            throw new ExternalServiceException("No se pudo conectar con Georef.", exception);
        }
        catch (BrokenCircuitException exception)
        {
            throw new ExternalServiceException("Georef no está disponible temporalmente. Intentá nuevamente más tarde.", exception);
        }
        catch (System.Text.Json.JsonException exception)
        {
            throw new ExternalServiceException("Georef devolvió una respuesta inválida.", exception);
        }
    }

    private sealed class GeorefResponse
    {
        [JsonPropertyName("direcciones")]
        public List<GeorefAddress>? Direcciones { get; set; }
    }

    private sealed class GeorefAddress
    {
        [JsonPropertyName("nomenclatura")]
        public string Nomenclatura { get; set; } = string.Empty;

        [JsonPropertyName("provincia")]
        public NamedItem? Provincia { get; set; }

        [JsonPropertyName("municipio")]
        public NamedItem? Municipio { get; set; }

        [JsonPropertyName("localidad_censal")]
        public NamedItem? Localidad { get; set; }

        [JsonPropertyName("ubicacion")]
        public Location? Ubicacion { get; set; }
    }

    private sealed class NamedItem
    {
        [JsonPropertyName("nombre")]
        public string? Nombre { get; set; }
    }

    private sealed class Location
    {
        [JsonPropertyName("lat")]
        public double? Lat { get; set; }

        [JsonPropertyName("lon")]
        public double? Lon { get; set; }
    }
}
