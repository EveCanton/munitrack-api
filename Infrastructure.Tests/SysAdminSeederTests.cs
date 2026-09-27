using Domain.Enum;
using FluentAssertions;
using Infrastructure.Security;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Infrastructure.Tests;

public sealed class SysAdminSeederTests
{
    [Fact]
    public async Task SeedAsync_CreatesExactlyOneProtectedAccountWithHash()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var dbOptions = new DbContextOptionsBuilder<Infrastructure.MuniDbContext>()
            .UseSqlite(connection)
            .Options;
        await using var context = new Infrastructure.MuniDbContext(dbOptions);
        await context.Database.EnsureCreatedAsync();
        var passwordHasher = new BcryptPasswordHasher();
        var seeder = new SysAdminSeeder(context, passwordHasher, Options.Create(new SysAdminSettings
        {
            Enabled = true,
            NLegajo = 1,
            Dni = 30123456,
            Name = "Evelyn",
            LastName = "Admin",
            Email = "sysadmin@example.com",
            Phone = "3415550000",
            Password = "Admin!123"
        }));

        await seeder.SeedAsync(CancellationToken.None);
        await seeder.SeedAsync(CancellationToken.None);

        var sysAdmins = await context.Operators.IgnoreQueryFilters()
            .Where(item => item.Role == Role.SysAdmin)
            .ToListAsync();
        sysAdmins.Should().ContainSingle();
        sysAdmins[0].PasswordHash.Should().NotBe("Admin!123");
        passwordHasher.Verify("Admin!123", sysAdmins[0].PasswordHash).Should().BeTrue();
    }
}
