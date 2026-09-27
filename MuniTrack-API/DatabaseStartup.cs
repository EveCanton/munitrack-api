using Infrastructure;
using Infrastructure.Security;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace MuniTrack_API;

public static class DatabaseStartup
{
    public static async Task InitializeDatabaseAsync(
        this WebApplication app,
        CancellationToken cancellationToken = default)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<MuniDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
            .CreateLogger("DatabaseStartup");

        var pendingMigrations = await context.Database.GetPendingMigrationsAsync(cancellationToken);
        if (pendingMigrations.Any())
        {
            BackupSqliteDatabase(context, logger);
            await context.Database.MigrateAsync(cancellationToken);
        }

        await scope.ServiceProvider.GetRequiredService<SysAdminSeeder>().SeedAsync(cancellationToken);
    }

    private static void BackupSqliteDatabase(MuniDbContext context, ILogger logger)
    {
        var connectionString = context.Database.GetConnectionString();
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return;
        }

        var dataSource = new SqliteConnectionStringBuilder(connectionString).DataSource;
        if (string.IsNullOrWhiteSpace(dataSource))
        {
            return;
        }

        var databasePath = Path.GetFullPath(dataSource);
        if (!File.Exists(databasePath))
        {
            return;
        }

        var databaseDirectory = Path.GetDirectoryName(databasePath) ?? AppContext.BaseDirectory;
        var backupDirectory = Path.Combine(databaseDirectory, "backups");
        Directory.CreateDirectory(backupDirectory);
        var backupPath = Path.Combine(
            backupDirectory,
            $"MuniTrack-{DateTime.UtcNow:yyyyMMdd-HHmmss}.db");
        File.Copy(databasePath, backupPath, overwrite: false);
        logger.LogInformation("Se creó un respaldo de SQLite en {BackupPath}", backupPath);

        foreach (var oldBackup in new DirectoryInfo(backupDirectory)
                     .GetFiles("MuniTrack-*.db")
                     .OrderByDescending(file => file.CreationTimeUtc)
                     .Skip(5))
        {
            oldBackup.Delete();
        }
    }
}
