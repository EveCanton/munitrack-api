using FluentAssertions;
using Infrastructure.Security;

namespace Infrastructure.Tests;

public sealed class PasswordServiceTests
{
    [Fact]
    public void Hash_DoesNotStorePlainText_AndCanBeVerified()
    {
        var service = new BcryptPasswordHasher();

        var hash = service.Hash("Segura!123");

        hash.Should().NotBe("Segura!123");
        service.Verify("Segura!123", hash).Should().BeTrue();
        service.Verify("incorrecta", hash).Should().BeFalse();
    }

    [Fact]
    public void TemporaryPassword_IsRandomAndHasExpectedLength()
    {
        var service = new TemporaryPasswordGenerator();

        var first = service.Generate();
        var second = service.Generate();

        first.Should().HaveLength(12);
        second.Should().HaveLength(12);
        first.Should().NotBe(second);
    }
}
