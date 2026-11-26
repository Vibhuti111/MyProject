namespace Usermanagment.Configuration;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public required string Key { get; set; }

    public string Issuer { get; set; } = string.Empty;

    public string Audience { get; set; } = string.Empty;

    public int ExpirationMinutes { get; set; } = 60;
}
