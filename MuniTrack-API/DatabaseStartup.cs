using Infrastructure;
using Infrastructure.Security;
using Microsoft.EntityFrameworkCore;

namespace MuniTrack_API;

public static class DatabaseStartup
{
    public static async Task InitializeDatabaseAsync(
        this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<MuniDbContext>();
        await context.Database.MigrateAsync();

        await scope.ServiceProvider.GetRequiredService<SysAdminSeeder>()
            .SeedAsync(app.Environment.IsDevelopment());
    }
}
