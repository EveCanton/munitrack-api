using Application.Interfaces;
using Domain.Entities;
using Domain.Enum;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Infrastructure.Security;

public sealed class SysAdminSettings
{
    public const string SectionName = "SysAdmin";
    public bool Enabled { get; set; } = true;
    public int NLegajo { get; set; }
    public int Dni { get; set; }
    public string Name { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public sealed class SysAdminSeeder(
    MuniDbContext context,
    IPasswordHasher passwordHasher,
    IOptions<SysAdminSettings> settings)
{
    public async Task SeedAsync(bool useDevelopmentDefaults)
    {
        var options = settings.Value;
        if (!options.Enabled)
        {
            return;
        }

        if (await context.Operators.IgnoreQueryFilters()
                .AnyAsync(item => item.Role == Role.SysAdmin))
        {
            return;
        }

        if (useDevelopmentDefaults && options.NLegajo == 0)
        {
            context.AddDevelopmentSysAdmin(passwordHasher);
            await context.SaveChangesAsync();
            return;
        }

        if (options.NLegajo <= 0 || options.Dni <= 0 ||
            string.IsNullOrWhiteSpace(options.Name) ||
            string.IsNullOrWhiteSpace(options.LastName) ||
            string.IsNullOrWhiteSpace(options.Email) ||
            string.IsNullOrWhiteSpace(options.Phone) ||
            options.Password.Length < 8)
        {
            throw new InvalidOperationException(
                "La configuración inicial de SysAdmin está incompleta o la contraseña tiene menos de 8 caracteres.");
        }

        context.Operators.Add(new Operator
        {
            NLegajo = options.NLegajo,
            DNI = options.Dni,
            Name = options.Name.Trim(),
            LastName = options.LastName.Trim(),
            Email = options.Email.Trim().ToLowerInvariant(),
            Phone = options.Phone.Trim(),
            PasswordHash = passwordHasher.Hash(options.Password),
            Role = Role.SysAdmin
        });
        await context.SaveChangesAsync();
    }
}
