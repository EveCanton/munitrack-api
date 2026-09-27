using System.Net;
using System.Text;
using Application.Common;
using FluentAssertions;
using Infrastructure.ExternalServices;
using Polly.CircuitBreaker;
using Polly.Timeout;

namespace Infrastructure.Tests;

public sealed class GeorefClientTests
{
    [Fact]
    public async Task NormalizeAddressAsync_MapsOfficialResponse()
    {
        const string json = """
        {
          "direcciones": [{
            "nomenclatura": "AV. SAN MARTIN 100, GRANADERO BAIGORRIA",
            "provincia": { "nombre": "Santa Fe" },
            "municipio": { "nombre": "Granadero Baigorria" },
            "localidad_censal": { "nombre": "Granadero Baigorria" },
            "ubicacion": { "lat": -32.85, "lon": -60.70 }
          }]
        }
        """;
        var client = CreateClient(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        });

        var result = await client.NormalizeAddressAsync("San Martín 100", CancellationToken.None);

        result.LocationVerified.Should().BeTrue();
        result.Municipality.Should().Be("Granadero Baigorria");
        result.Latitude.Should().Be(-32.85);
    }

    [Fact]
    public async Task NormalizeAddressAsync_WhenNoResults_ReturnsNotFound()
    {
        var client = CreateClient(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{\"direcciones\":[]}", Encoding.UTF8, "application/json")
        });

        var action = () => client.NormalizeAddressAsync("inexistente", CancellationToken.None);

        await action.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task CircuitBreaker_OpensAfterFiveFailedOperations()
    {
        var policy = GeorefResiliencePolicies.CreateCircuitBreakerPolicy();
        for (var attempt = 0; attempt < 5; attempt++)
        {
            using var response = await policy.ExecuteAsync(() =>
                Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)));
        }

        var action = () => policy.ExecuteAsync(() =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)));

        await action.Should().ThrowAsync<BrokenCircuitException<HttpResponseMessage>>();
    }

    [Fact]
    public async Task Retry_PerformsThreeRetriesForTransientFailures()
    {
        var attempts = 0;
        var policy = GeorefResiliencePolicies.CreateRetryPolicy();

        using var response = await policy.ExecuteAsync(() =>
        {
            attempts++;
            return Task.FromResult(new HttpResponseMessage(
                attempts < 4 ? HttpStatusCode.ServiceUnavailable : HttpStatusCode.OK));
        });

        attempts.Should().Be(4);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Timeout_StopsAnAttemptAfterFiveSeconds()
    {
        var policy = GeorefResiliencePolicies.CreateTimeoutPolicy();

        var action = () => policy.ExecuteAsync(async cancellationToken =>
        {
            await Task.Delay(TimeSpan.FromSeconds(10), cancellationToken);
            return new HttpResponseMessage(HttpStatusCode.OK);
        }, CancellationToken.None);

        await action.Should().ThrowAsync<TimeoutRejectedException>();
    }

    private static GeorefClient CreateClient(Func<HttpRequestMessage, HttpResponseMessage> responseFactory)
    {
        var httpClient = new HttpClient(new StubHandler(responseFactory))
        {
            BaseAddress = new Uri("https://example.test/")
        };
        return new GeorefClient(httpClient);
    }

    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> responseFactory)
        : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken) =>
            Task.FromResult(responseFactory(request));
    }
}
