namespace QuickBite.Features.Auth.Responses;

public record LoginResponse(UserResponse User, TokenResponse Tokens);

