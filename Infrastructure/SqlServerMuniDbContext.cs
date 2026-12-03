using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Infrastructure;

public sealed class SqlServerMuniDbContext(DbContextOptions<SqlServerMuniDbContext> options)
    : MuniDbContext(options);

public sealed class SqlServerMuniDbContextFactory : IDesignTimeDbContextFactory<SqlServerMuniDbContext>
{
    public SqlServerMuniDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<SqlServerMuniDbContext>()
            .UseSqlServer("Server=localhost;Database=MuniTrackDesign;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;
        return new SqlServerMuniDbContext(options);
    }
}
