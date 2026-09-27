namespace Infrastructure.Security;

public sealed class JwtSettings
{
    public const string SectionName = "Authentication";
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string SecretForKey { get; set; } = string.Empty;
    public int ExpirationMinutes { get; set; } = 60;
}
