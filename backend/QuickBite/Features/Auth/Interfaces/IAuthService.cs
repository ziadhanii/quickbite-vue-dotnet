namespace QuickBite.Features.Auth.Interfaces;

public interface IAuthService
{
    Task<Result> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
    Task<Result<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);

    Task<Result<TokenResponse>> RefreshTokenAsync(RefreshTokenRequest request,
        CancellationToken cancellationToken = default);

    Task<Result> RevokeRefreshTokenAsync(string userId, CancellationToken cancellationToken = default);
    Task<Result<UserResponse>> GetProfileAsync(string userId, CancellationToken cancellationToken = default);

    Task<Result<UserResponse>> UpdateProfileAsync(string userId, UpdateProfileRequest request,
        CancellationToken cancellationToken = default);

    Task<Result> ChangePasswordAsync(string userId, ChangePasswordRequest request,
        CancellationToken cancellationToken = default);

    Task<Result> ConfirmEmailAsync(ConfirmEmailRequest request, CancellationToken cancellationToken = default);
    Task<Result> ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken cancellationToken = default);
    Task<Result> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<UserResponse>>> GetAllUsersAsync(CancellationToken cancellationToken = default);
}

