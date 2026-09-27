using Application.Common;
using Application.Interfaces;
using Application.Services;
using Domain.Entities;
using Domain.Enum;
using Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace Application.Tests;

public sealed class AuthorizationRuleTests
{
    [Fact]
    public async Task OperatorService_DoesNotExposeSysAdminForManagement()
    {
        var repository = new Mock<IOperatorRepository>();
        repository.Setup(item => item.GetByLegajoAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Operator { NLegajo = 1, Role = Role.SysAdmin });
        var service = new OperatorService(repository.Object, Mock.Of<IPasswordHasher>());

        var action = () => service.GetByLegajoAsync(1, CancellationToken.None);

        await action.Should().ThrowAsync<ForbiddenException>()
            .WithMessage("*SysAdmin*");
    }
}
