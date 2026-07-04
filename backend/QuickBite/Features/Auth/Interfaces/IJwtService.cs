namespace QuickBite.Features.Auth.Interfaces;

public interface IJwtService
{
    string GenerateAccessToken(ApplicationUser user, IList<string> roles);
    string GenerateRefreshToken();
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string? token);
    TokenResponse CreateTokenResponse(ApplicationUser user, IList<string> roles);
}

