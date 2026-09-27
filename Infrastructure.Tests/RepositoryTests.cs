using Domain.Entities;
using Domain.Enum;
using FluentAssertions;
using Infrastructure.Repository;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Tests;

public sealed class RepositoryTests
{
    [Fact]
    public async Task IncidenceRepository_LoadsRelationsAndHidesSoftDeletedRows()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<Infrastructure.MuniDbContext>()
            .UseSqlite(connection)
            .Options;
        await using var context = new Infrastructure.MuniDbContext(options);
        await context.Database.EnsureCreatedAsync();
        var citizen = new Citizen
        {
            DNI = 12345678, Name = "Ana", LastName = "Pérez", Address = "Calle 1",
            Phone = "3415551212", Email = "ana@example.com", PasswordHash = "hash"
        };
        var operatorEntity = new Operator
        {
            NLegajo = 1, DNI = 23456789, Name = "Leo", LastName = "Gómez",
            Phone = "3415551313", Email = "leo@example.com", PasswordHash = "hash",
            Role = Role.OperatorBasic
        };
        var area = new Area { Name = "Obras" };
        context.AddRange(citizen, operatorEntity, area);
        await context.SaveChangesAsync();
        context.Incidences.AddRange(
            new Incidence
            {
                Citizen = citizen, Operator = operatorEntity, Area = area,
                Description = "Incidencia visible", Address = "Calle 1", Type = IncidenceType.Complaint
            },
            new Incidence
            {
                Citizen = citizen, Operator = operatorEntity, Area = area,
                Description = "Incidencia eliminada", Address = "Calle 2", Type = IncidenceType.Others,
                IsDeleted = true
            });
        await context.SaveChangesAsync();
        var repository = new IncidenceRepository(context);

        var results = await repository.GetAllAsync(CancellationToken.None);

        results.Should().ContainSingle();
        results[0].Citizen.Name.Should().Be("Ana");
        results[0].Area.Name.Should().Be("Obras");
    }
}
