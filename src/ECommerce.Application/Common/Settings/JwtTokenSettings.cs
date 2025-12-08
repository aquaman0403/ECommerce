namespace ECommerce.Application.Common.Settings;

public class JwtTokenSettings
{
    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public double ExpireMinutes { get; set; }
    public int RefreshTokenExpiryDays { get; set; } = 7;
}