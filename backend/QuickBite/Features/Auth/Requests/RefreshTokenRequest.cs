namespace QuickBite.Features.Auth.Requests;

public record RefreshTokenRequest(string AccessToken, string RefreshToken);

