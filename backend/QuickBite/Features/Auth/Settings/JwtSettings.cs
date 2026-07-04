
namespace QuickBite.Features.Auth.Settings;

public class JwtSettings
{
    [Required]
    public string Secret { get; set; } = default!;

    [Required]
    public string Issuer { get; set; } = default!;

    [Required]
    public string Audience { get; set; } = default!;

    [Range(1, int.MaxValue)]
    public int TokenExpirationInMinutes { get; set; }

    [Range(1, int.MaxValue)]
    public int RefreshTokenExpirationInDays { get; set; }
}

