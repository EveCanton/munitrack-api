using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using FluentAssertions;
using Microsoft.IdentityModel.Tokens;

namespace Web.Tests;

public sealed class ApiSecurityTests(MuniTrackWebApplicationFactory factory)
    : IClassFixture<MuniTrackWebApplicationFactory>
{
    [Fact]
    public async Task Health_IsPublicAndHealthy()
    {
        var response = await factory.CreateClient().GetAsync("/health");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task MunicipalEndpoint_WithoutToken_ReturnsUnauthorized()
    {
        var response = await factory.CreateClient().GetAsync("/api/areas");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task InvalidLogin_ReturnsUnauthorized()
    {
        await factory.SeedAsync();
        var response = await factory.CreateClient().PostAsJsonAsync("/api/auth/operators/login", new
        {
            nLegajo = 100,
            password = "incorrecta"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task OperatorBasic_CannotCreateOperators()
    {
        await factory.SeedAsync();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            await LoginOperatorAsync(client, 200, "Basic!123"));

        var response = await client.PostAsJsonAsync("/api/operators", new
        {
            nLegajo = 300,
            dni = 20444555,
            name = "Nuevo",
            lastName = "Operador",
            password = "Nueva!123",
            phone = "3415554000",
            email = "nuevo@example.com",
            role = "OperatorBasic"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Citizen_CanReadMeButNotMunicipalCitizenRoutes()
    {
        await factory.SeedAsync();
        using var client = factory.CreateClient();
        var login = await client.PostAsJsonAsync("/api/auth/citizens/login", new
        {
            dni = 30111222,
            password = "Citizen!123"
        });
        login.EnsureSuccessStatusCode();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            await ReadTokenAsync(login));

        var meResponse = await client.GetAsync("/api/citizens/me");
        var municipalResponse = await client.GetAsync("/api/citizens/30111222");

        meResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        municipalResponse.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task ExpiredToken_ReturnsUnauthorized()
    {
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            CreateExpiredToken());

        var response = await client.GetAsync("/api/areas");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task OperatorElite_CanCreateOperators()
    {
        await factory.SeedAsync();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            await LoginOperatorAsync(client, 100, "Elite!123"));

        var response = await client.PostAsJsonAsync("/api/operators", new
        {
            nLegajo = 400,
            dni = 20444666,
            name = "Nueva",
            lastName = "Operadora",
            password = "Nueva!123",
            phone = "3415554000",
            email = "operadora400@example.com",
            role = "OperatorElite"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var body = await response.Content.ReadAsStringAsync();
        body.Should().NotContain("passwordHash");
    }

    [Fact]
    public async Task Areas_RejectDuplicatesAndUseSoftDelete()
    {
        await factory.SeedAsync();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            await LoginOperatorAsync(client, 100, "Elite!123"));
        var name = $"Área {Guid.NewGuid():N}";

        var created = await client.PostAsJsonAsync("/api/areas", new { name, description = "Prueba" });
        created.StatusCode.Should().Be(HttpStatusCode.Created);
        using var createdJson = JsonDocument.Parse(await created.Content.ReadAsStringAsync());
        var id = createdJson.RootElement.GetProperty("id").GetInt32();

        var duplicate = await client.PostAsJsonAsync("/api/areas", new { name, description = "Otra" });
        duplicate.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var deleted = await client.DeleteAsync($"/api/areas/{id}");
        deleted.StatusCode.Should().Be(HttpStatusCode.NoContent);
        var list = await client.GetStringAsync("/api/areas");
        list.Should().NotContain(name);
    }

    private static async Task<string> LoginOperatorAsync(
        HttpClient client,
        int legajo,
        string password)
    {
        var response = await client.PostAsJsonAsync("/api/auth/operators/login", new
        {
            nLegajo = legajo,
            password
        });
        response.EnsureSuccessStatusCode();
        return await ReadTokenAsync(response);
    }

    private static async Task<string> ReadTokenAsync(HttpResponseMessage response)
    {
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return document.RootElement.GetProperty("accessToken").GetString()!;
    }

    private static string CreateExpiredToken()
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes("tests-only-secret-key-with-more-than-32-characters"));
        var token = new JwtSecurityToken(
            issuer: "MuniTrack.Tests",
            audience: "MuniTrack.Tests.Client",
            claims:
            [
                new Claim(JwtRegisteredClaimNames.Sub, "200"),
                new Claim("role", "OperatorBasic")
            ],
            notBefore: DateTime.UtcNow.AddMinutes(-10),
            expires: DateTime.UtcNow.AddMinutes(-5),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
