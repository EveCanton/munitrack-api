using Application.Common;
using Application.Dtos;
using Application.Interfaces;
using Application.Services;
using Domain.Entities;
using Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace Application.Tests;

public sealed class CitizenServiceTests
{
    [Fact]
    public async Task CreateAsync_HashesAndReturnsTheTemporaryPasswordOnce()
    {
        var repository = new Mock<ICitizenRepository>();
        repository.Setup(item => item.GetByDniAsync(12345678, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Citizen?)null);
        repository.Setup(item => item.ExistsByEmailAsync("ana@example.com", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        Citizen? storedCitizen = null;
        repository.Setup(item => item.AddAsync(It.IsAny<Citizen>(), It.IsAny<CancellationToken>()))
            .Callback<Citizen, CancellationToken>((citizen, _) => storedCitizen = citizen)
            .Returns(Task.CompletedTask);

        var hasher = new Mock<IPasswordHasher>();
        hasher.Setup(item => item.Hash("Temporal!123")).Returns("HASH");
        var generator = Mock.Of<ITemporaryPasswordGenerator>(item => item.Generate() == "Temporal!123");
        var service = new CitizenService(repository.Object, hasher.Object, generator);

        var result = await service.CreateAsync(new CitizenRequest
        {
            Dni = 12345678,
            Name = "Ana",
            LastName = "Pérez",
            Email = "ANA@example.com",
            Phone = "3415551212",
            Address = "San Martín 100"
        }, CancellationToken.None);

        result.TemporaryPassword.Should().Be("Temporal!123");
        storedCitizen.Should().NotBeNull();
        storedCitizen!.PasswordHash.Should().Be("HASH");
        storedCitizen.MustChangePassword.Should().BeTrue();
        storedCitizen.Email.Should().Be("ana@example.com");
        repository.Verify(item => item.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WhenDniExists_ReturnsConflict()
    {
        var repository = new Mock<ICitizenRepository>();
        repository.Setup(item => item.GetByDniAsync(12345678, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Citizen { DNI = 12345678 });
        var service = new CitizenService(
            repository.Object,
            Mock.Of<IPasswordHasher>(),
            Mock.Of<ITemporaryPasswordGenerator>());

        var action = () => service.CreateAsync(new CitizenRequest
        {
            Dni = 12345678,
            Name = "Ana",
            LastName = "Pérez",
            Email = "ana@example.com",
            Phone = "3415551212",
            Address = "San Martín 100"
        }, CancellationToken.None);

        await action.Should().ThrowAsync<ConflictException>();
    }
}
