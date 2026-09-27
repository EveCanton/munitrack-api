using System.Security.Cryptography;
using Application.Interfaces;

namespace Infrastructure.Security;

public sealed class BcryptPasswordHasher : IPasswordHasher
{
    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);

    public bool Verify(string password, string passwordHash) =>
        BCrypt.Net.BCrypt.Verify(password, passwordHash);
}

public sealed class TemporaryPasswordGenerator : ITemporaryPasswordGenerator
{
    private const string AllowedCharacters =
        "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789!@$?";

    public string Generate()
    {
        Span<char> password = stackalloc char[12];
        for (var index = 0; index < password.Length; index++)
        {
            password[index] = AllowedCharacters[RandomNumberGenerator.GetInt32(AllowedCharacters.Length)];
        }

        return new string(password);
    }
}
