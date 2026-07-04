namespace QuickBite.Features.Auth.Services;

public class AuthService(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager,
    IEmailService emailService,
    IFileService fileService,
    IJwtService jwtService,
    IOptions<JwtSettings> jwtOptions,
    TimeProvider timeProvider,
    ILogger<AuthService> logger) : IAuthService
{
    private readonly JwtSettings _jwtSettings = jwtOptions.Value;

    public async Task<Result> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var existingUser = await userManager.FindByEmailAsync(request.Email);

        if (existingUser != null)
        {
            logger.LogWarning("Registration failed: Email {Email} already exists.", request.Email);
            return Result.Failure(AuthErrors.EmailAlreadyExists);
        }

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            CreatedOn = timeProvider.GetUtcNow().UtcDateTime
        };

        var result = await userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));

            logger.LogWarning("Registration failed for {Email}: {Errors}", request.Email, errors);

            return Result.Failure(new Error("Auth.RegisterFailed", errors, StatusCodes.Status400BadRequest));
        }

        var roleResult = await userManager.AddToRoleAsync(user, Roles.Customer);

        if (!roleResult.Succeeded)
        {
            logger.LogError("Failed to assign Customer role to user {Email}. Rolling back user creation.",
                request.Email);

            await userManager.DeleteAsync(user);

            return Result.Failure(AuthErrors.RoleAssignmentFailed);
        }

        logger.LogInformation("Successfully registered user {Email}.", request.Email);

        var token = await userManager.GenerateEmailConfirmationTokenAsync(user);

        var encodedToken = Base64UrlEncode(token);

        await emailService.SendEmailConfirmationAsync(user.Email, encodedToken, cancellationToken);

        return Result.Success();
    }

    public async Task<Result<LoginResponse>> LoginAsync(LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByEmailAsync(request.Email);

        if (user == null)
        {
            logger.LogWarning("Login failed: User {Email} not found.", request.Email);
            return Result.Failure<LoginResponse>(AuthErrors.InvalidCredentials);
        }

        if (await userManager.IsLockedOutAsync(user))
        {
            logger.LogWarning("Login failed: User {Email} is locked out.", request.Email);
            return Result.Failure<LoginResponse>(new Error("Auth.LockedOut", "Account is locked. Try again later.",
                StatusCodes.Status401Unauthorized));
        }

        if (!await userManager.CheckPasswordAsync(user, request.Password))
        {
            logger.LogWarning("Login failed: Invalid password for {Email}.", request.Email);
            await userManager.AccessFailedAsync(user);
            return Result.Failure<LoginResponse>(AuthErrors.InvalidCredentials);
        }

        await userManager.ResetAccessFailedCountAsync(user);

        if (!await userManager.IsEmailConfirmedAsync(user))
        {
            logger.LogWarning("Login failed: Email {Email} is not confirmed.", request.Email);
            return Result.Failure<LoginResponse>(AuthErrors.EmailNotConfirmed);
        }

        var roles = await userManager.GetRolesAsync(user);

        var tokenResponse = jwtService.CreateTokenResponse(user, roles);

        user.RefreshToken = HashToken(tokenResponse.RefreshToken);

        user.RefreshTokenExpiryTime =
            timeProvider.GetUtcNow().AddDays(_jwtSettings.RefreshTokenExpirationInDays).UtcDateTime;

        var updateResult = await userManager.UpdateAsync(user);

        if (!updateResult.Succeeded)
        {
            logger.LogError("Failed to update refresh token for user {Email}.", request.Email);
            return Result.Failure<LoginResponse>(AuthErrors.UpdateFailed);
        }

        logger.LogInformation("Successfully logged in user {Email}.", request.Email);

        var userResponse = user.Adapt<UserResponse>() with { Roles = roles };

        return Result.Success(new LoginResponse(userResponse, tokenResponse));
    }

    public async Task<Result<TokenResponse>> RefreshTokenAsync(RefreshTokenRequest request,
        CancellationToken cancellationToken = default)
    {
        var principal = jwtService.GetPrincipalFromExpiredToken(request.AccessToken);

        if (principal == null)
        {
            logger.LogWarning("Refresh token failed: Invalid access token.");

            return Result.Failure<TokenResponse>(AuthErrors.InvalidRefreshToken);
        }

        var email = principal.FindFirstValue(ClaimTypes.Email);

        if (email == null)
            return Result.Failure<TokenResponse>(AuthErrors.InvalidRefreshToken);

        var user = await userManager.FindByEmailAsync(email);

        if (user == null || user.RefreshToken == null ||
            user.RefreshTokenExpiryTime <= timeProvider.GetUtcNow().UtcDateTime)
        {
            logger.LogWarning("Refresh token failed: User {Email} not found, or token missing/expired.", email);
            return Result.Failure<TokenResponse>(AuthErrors.ExpiredRefreshToken);
        }

        if (!VerifyTokenHash(request.RefreshToken, user.RefreshToken))
        {
            logger.LogWarning("Refresh token failed: Hash mismatch for user {Email}.", email);
            return Result.Failure<TokenResponse>(AuthErrors.InvalidRefreshToken);
        }

        var roles = await userManager.GetRolesAsync(user);

        var tokenResponse = jwtService.CreateTokenResponse(user, roles);

        user.RefreshToken = HashToken(tokenResponse.RefreshToken);

        user.RefreshTokenExpiryTime =
            timeProvider.GetUtcNow().AddDays(_jwtSettings.RefreshTokenExpirationInDays).UtcDateTime;

        var updateResult = await userManager.UpdateAsync(user);

        if (!updateResult.Succeeded)
            return Result.Failure<TokenResponse>(AuthErrors.UpdateFailed);

        logger.LogInformation("Successfully refreshed tokens for user {Email}.", email);

        return Result.Success(tokenResponse);
    }

    public async Task<Result> RevokeRefreshTokenAsync(string userId, CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId);

        if (user == null)
            return Result.Failure(AuthErrors.UserNotFound);

        user.RefreshToken = null;

        user.RefreshTokenExpiryTime = null;

        await userManager.UpdateSecurityStampAsync(user);

        var updateResult = await userManager.UpdateAsync(user);

        if (!updateResult.Succeeded)
            return Result.Failure(AuthErrors.UpdateFailed);

        logger.LogInformation("Successfully revoked all sessions for user ID {UserId}.", userId);

        return Result.Success();
    }

    public async Task<Result<UserResponse>> GetProfileAsync(string userId,
        CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId);

        if (user == null)
            return Result.Failure<UserResponse>(AuthErrors.UserNotFound);

        var roles = await userManager.GetRolesAsync(user);

        return Result.Success(user.Adapt<UserResponse>() with { Roles = roles });
    }

    public async Task<Result<UserResponse>> UpdateProfileAsync(string userId, UpdateProfileRequest request,
        CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId);

        if (user == null)
            return Result.Failure<UserResponse>(AuthErrors.UserNotFound);

        user.FirstName = request.FirstName;
        user.LastName = request.LastName;

        if (request.Image != null && request.Image.Length > 0)
        {
            if (!string.IsNullOrEmpty(user.ImageUrl))
            {
                await fileService.DeleteImageAsync(user.ImageUrl, cancellationToken);
            }

            var saveResult = await fileService.SaveImageAsync(request.Image, cancellationToken);

            if (saveResult.IsFailure)
                return Result.Failure<UserResponse>(saveResult.Error);

            user.ImageUrl = saveResult.Value;
        }

        var updateResult = await userManager.UpdateAsync(user);

        if (!updateResult.Succeeded)
            return Result.Failure<UserResponse>(AuthErrors.UpdateFailed);

        logger.LogInformation("Successfully updated profile for user ID {UserId}.", userId);

        var roles = await userManager.GetRolesAsync(user);

        return Result.Success(user.Adapt<UserResponse>() with { Roles = roles });
    }

    public async Task<Result> ChangePasswordAsync(string userId, ChangePasswordRequest request,
        CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByIdAsync(userId);

        if (user == null)
            return Result.Failure(AuthErrors.UserNotFound);

        var result = await userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return Result.Failure(new Error("Auth.ChangePasswordFailed", errors, StatusCodes.Status400BadRequest));
        }

        logger.LogInformation("Successfully changed password for user ID {UserId}.", userId);
        return Result.Success();
    }

    public async Task<Result> ConfirmEmailAsync(ConfirmEmailRequest request,
        CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByEmailAsync(request.Email);

        if (user == null)
            return Result.Failure(AuthErrors.UserNotFound);

        var decodedToken = Base64UrlDecode(request.Token);

        var result = await userManager.ConfirmEmailAsync(user, decodedToken);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return Result.Failure(new Error("Auth.EmailConfirmationFailed", errors, StatusCodes.Status400BadRequest));
        }

        logger.LogInformation("Successfully confirmed email for user {Email}.", request.Email);

        return Result.Success();
    }

    public async Task<Result> ForgotPasswordAsync(ForgotPasswordRequest request,
        CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByEmailAsync(request.Email);

        if (user == null || !await userManager.IsEmailConfirmedAsync(user))
        {
            logger.LogInformation("Forgot password requested for non-existent or unconfirmed email {Email}.",
                request.Email);

            return Result.Success();
        }

        var token = await userManager.GeneratePasswordResetTokenAsync(user);

        var encodedToken = Base64UrlEncode(token);

        var emailResult = await emailService.SendPasswordResetAsync(user.Email!, encodedToken, cancellationToken);

        if (emailResult.IsFailure)
        {
            logger.LogError("Failed to send password reset email to {Email}.", request.Email);
            return Result.Failure(AuthErrors.EmailSendFailed);
        }

        logger.LogInformation("Successfully generated password reset token and sent email to {Email}.", request.Email);

        return Result.Success();
    }

    public async Task<Result> ResetPasswordAsync(ResetPasswordRequest request,
        CancellationToken cancellationToken = default)
    {
        var user = await userManager.FindByEmailAsync(request.Email);

        if (user == null)
            return Result.Failure(AuthErrors.InvalidOtp);

        var decodedToken = Base64UrlDecode(request.Otp);

        var result = await userManager.ResetPasswordAsync(user, decodedToken, request.NewPassword);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return Result.Failure(new Error("Auth.PasswordResetFailed", errors, StatusCodes.Status400BadRequest));
        }

        logger.LogInformation("Successfully reset password for user {Email}.", request.Email);

        return Result.Success();
    }

    public async Task<Result<IEnumerable<UserResponse>>> GetAllUsersAsync(CancellationToken cancellationToken = default)
    {
        var users = await userManager.Users
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var userRoles = await BuildUserRoleDictionaryAsync(cancellationToken);

        var responses = users.Select(u =>
            u.Adapt<UserResponse>() with
            {
                Roles = userRoles.TryGetValue(u.Id, out var roles) ? roles : []
            });

        return Result.Success(responses);
    }

    private async Task<IReadOnlyDictionary<string, IReadOnlyList<string>>> BuildUserRoleDictionaryAsync(
        CancellationToken cancellationToken)
    {
        var roleNames = await roleManager.Roles
            .AsNoTracking()
            .Select(r => r.Name!)
            .ToListAsync(cancellationToken);

        var result = new Dictionary<string, List<string>>();

        foreach (var roleName in roleNames)
        {
            var usersInRole = await userManager.GetUsersInRoleAsync(roleName);

            foreach (var user in usersInRole)
            {
                if (!result.TryGetValue(user.Id, out var userRoleList))
                {
                    userRoleList = [];
                    result[user.Id] = userRoleList;
                }

                userRoleList.Add(roleName);
            }
        }

        return result.ToDictionary(
            kvp => kvp.Key,
            kvp => (IReadOnlyList<string>)kvp.Value);
    }

    private static string Base64UrlEncode(string token)
    {
        return WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
    }

    private static string Base64UrlDecode(string encodedToken)
    {
        try
        {
            return Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(encodedToken));
        }
        catch (FormatException)
        {
            return string.Empty;
        }
    }

    private static string HashToken(string token)
    {
        var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToBase64String(hashBytes);
    }

    private static bool VerifyTokenHash(string token, string hash)
    {
        return HashToken(token) == hash;
    }
}