using Domain.Entities;
using Domain.Enum;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class MuniDbContext : DbContext
{
    public MuniDbContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<Operator> Operators { get; set; } = null!;
    public DbSet<Citizen> Citizens { get; set; } = null!;
    public DbSet<Incidence> Incidences { get; set; } = null!;
    public DbSet<Area> Areas { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Operator>(entity =>
        {
            entity.HasKey(item => item.NLegajo);
            if (Database.IsSqlServer()) entity.Property(item => item.NLegajo).ValueGeneratedNever();
            entity.Property(item => item.Name).HasMaxLength(100).IsRequired();
            entity.Property(item => item.LastName).HasMaxLength(100).IsRequired();
            entity.Property(item => item.PasswordHash).HasMaxLength(200).IsRequired();
            entity.Property(item => item.Phone).HasMaxLength(30).IsRequired();
            entity.Property(item => item.Email).HasMaxLength(200).IsRequired();
            entity.Property(item => item.Role).HasConversion<string>().HasMaxLength(30);
            entity.HasIndex(item => item.DNI).IsUnique();
            entity.HasIndex(item => item.Email).IsUnique();
            entity.HasQueryFilter(item => !item.IsDeleted);
        });

        modelBuilder.Entity<Citizen>(entity =>
        {
            entity.HasKey(item => item.DNI);
            if (Database.IsSqlServer()) entity.Property(item => item.DNI).ValueGeneratedNever();
            entity.Property(item => item.Name).HasMaxLength(100).IsRequired();
            entity.Property(item => item.LastName).HasMaxLength(100).IsRequired();
            entity.Property(item => item.Address).HasMaxLength(300).IsRequired();
            entity.Property(item => item.Phone).HasMaxLength(30).IsRequired();
            entity.Property(item => item.Email).HasMaxLength(200).IsRequired();
            entity.Property(item => item.PasswordHash).HasMaxLength(200).IsRequired();
            entity.HasIndex(item => item.Email).IsUnique();
            entity.HasQueryFilter(item => !item.IsDeleted);
        });

        modelBuilder.Entity<Area>(entity =>
        {
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Name).HasMaxLength(100).IsRequired();
            entity.Property(item => item.Description).HasMaxLength(500);
            entity.HasIndex(item => item.Name).IsUnique();
            entity.HasQueryFilter(item => !item.IsDeleted);
        });

        modelBuilder.Entity<Incidence>(entity =>
        {
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Type).HasConversion<string>().HasMaxLength(30);
            entity.Property(item => item.State).HasConversion<string>().HasMaxLength(30);
            entity.Property(item => item.Description).HasMaxLength(1000).IsRequired();
            entity.Property(item => item.Address).HasMaxLength(300).IsRequired();
            entity.Property(item => item.NormalizedAddress).HasMaxLength(300);
            entity.Property(item => item.Province).HasMaxLength(100).IsRequired();
            entity.Property(item => item.Municipality).HasMaxLength(100).IsRequired();
            entity.Property(item => item.Locality).HasMaxLength(100).IsRequired();
            entity.HasQueryFilter(item => !item.IsDeleted);

            entity.HasOne(item => item.Citizen)
                .WithMany(item => item.Incidences)
                .HasForeignKey(item => item.CitizenDni)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(item => item.Operator)
                .WithMany(item => item.Incidences)
                .HasForeignKey(item => item.OperatorNLegajo)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(item => item.Area)
                .WithMany(item => item.Incidences)
                .HasForeignKey(item => item.AreaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        base.OnModelCreating(modelBuilder);
    }
}
