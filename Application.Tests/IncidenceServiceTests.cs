using Application.Common;
using Application.Dtos;
using Application.Interfaces;
using Application.Services;
using Domain.Entities;
using Domain.Enum;
using Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace Application.Tests;

public sealed class IncidenceServiceTests
{
    [Fact]
    public async Task CreateAsync_WhenGeorefIsUnavailable_SavesManualAddress()
    {
        var citizenRepository = new Mock<ICitizenRepository>();
        citizenRepository.Setup(item => item.GetByDniAsync(12345678, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Citizen { DNI = 12345678, Name = "Ana", LastName = "Pérez" });
        var operatorRepository = new Mock<IOperatorRepository>();
        operatorRepository.Setup(item => item.GetByLegajoAsync(10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Operator { NLegajo = 10, Name = "Leo", LastName = "Gómez" });
        var areaRepository = new Mock<IAreaRepository>();
        areaRepository.Setup(item => item.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Area { Id = 1, Name = "Obras" });
        var geography = new Mock<IGeographyService>();
        geography.Setup(item => item.NormalizeAddressAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ExternalServiceException("Georef caído"));
        var incidenceRepository = new Mock<IIncidenceRepository>();
        Incidence? stored = null;
        incidenceRepository.Setup(item => item.AddAsync(It.IsAny<Incidence>(), It.IsAny<CancellationToken>()))
            .Callback<Incidence, CancellationToken>((incidence, _) => stored = incidence)
            .Returns(Task.CompletedTask);
        var service = new IncidenceService(
            incidenceRepository.Object,
            citizenRepository.Object,
            operatorRepository.Object,
            areaRepository.Object,
            geography.Object);

        var result = await service.CreateAsync(new CreateIncidenceRequest
        {
            CitizenDni = 12345678,
            OperatorNLegajo = 10,
            AreaId = 1,
            Type = IncidenceType.Complaint,
            State = IncidenceState.Started,
            Date = DateTime.UtcNow,
            Description = "Hay una luminaria rota en la cuadra.",
            Address = "San Martín 100"
        }, CancellationToken.None);

        stored.Should().NotBeNull();
        result.LocationVerified.Should().BeFalse();
        result.Address.Should().Be("San Martín 100");
        result.NormalizedAddress.Should().BeNull();
        incidenceRepository.Verify(item => item.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
