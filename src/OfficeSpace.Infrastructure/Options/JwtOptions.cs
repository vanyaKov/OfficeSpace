namespace OfficeSpace.Infrastructure.Options;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Secret { get; set; } = string.Empty;
    public string Issuer { get; set; } = "OfficeSpace";
    public string Audience { get; set; } = "OfficeSpace.Client";
    public int AccessTokenMinutes { get; set; } = 30;
    public string RefreshTokenPepper { get; set; } = string.Empty;
}
