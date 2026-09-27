using Domain.Entities;
using Domain.Enum;
using Infrastructure;
using Infrastructure.Security;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Web.Tests;

public sealed class MuniTrackWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _databasePath = Path.Combine(
        Path.GetTempPath(),
        $"munitrack-tests-{Guid.NewGuid():N}.db");
    private readonly SemaphoreSlim _seedLock = new(1, 1);
    private bool _seeded;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureAppConfiguration((_, configuration) =>
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:MuniAPIDBConnectionString"] = $"Data Source={_databasePath}",
                ["Authentication:Issuer"] = "MuniTrack.Tests",
                ["Authentication:Audience"] = "MuniTrack.Tests.Client",
                ["Authentication:SecretForKey"] = "tests-only-secret-key-with-more-than-32-characters",
                ["Authentication:ExpirationMinutes"] = "60",
                ["SysAdmin:Enabled"] = "false"
            }));
    }

    public async Task SeedAsync()
    {
        await _seedLock.WaitAsync();
        try
        {
            if (_seeded)
            {
                return;
            }

            _ = CreateClient();
            await using var scope = Services.CreateAsyncScope();
            var context = scope.ServiceProvider.GetRequiredService<MuniDbContext>();
            var hasher = scope.ServiceProvider.GetRequiredService<Application.Interfaces.IPasswordHasher>();
            context.Operators.AddRange(
                new Operator
                {
                    NLegajo = 100, DNI = 20111222, Name = "Elena", LastName = "Elite",
                    Email = "elite@example.com", Phone = "3415551000",
                    PasswordHash = hasher.Hash("Elite!123"), Role = Role.OperatorElite
                },
                new Operator
                {
                    NLegajo = 200, DNI = 20333444, Name = "Bruno", LastName = "Basic",
                    Email = "basic@example.com", Phone = "3415552000",
                    PasswordHash = hasher.Hash("Basic!123"), Role = Role.OperatorBasic
                });
            context.Citizens.Add(new Citizen
            {
                DNI = 30111222, Name = "Carla", LastName = "Ciudadana",
                Email = "carla@example.com", Phone = "3415553000", Address = "San Martín 100",
                PasswordHash = hasher.Hash("Citizen!123"), MustChangePassword = false
            });
            await context.SaveChangesAsync();
            _seeded = true;
        }
        finally
        {
            _seedLock.Release();
        }
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        _seedLock.Dispose();
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        if (File.Exists(_databasePath))
        {
            File.Delete(_databasePath);
        }
    }
}
