namespace QuickBite.Features.Auth.Errors;

public static class AuthErrors
{
    public static readonly Error InvalidCredentials =
        new("Auth.InvalidCredentials", "Invalid email or password.", StatusCodes.Status401Unauthorized);

    public static readonly Error EmailAlreadyExists =
        new("Auth.EmailAlreadyExists", "A user with this email already exists.", StatusCodes.Status409Conflict);

    public static readonly Error UserNotFound =
        new("Auth.UserNotFound", "User not found.", StatusCodes.Status404NotFound);

    public static readonly Error InvalidRefreshToken =
        new("Auth.InvalidRefreshToken", "Invalid refresh token.", StatusCodes.Status401Unauthorized);

    public static readonly Error ExpiredRefreshToken =
        new("Auth.ExpiredRefreshToken", "Refresh token has expired.", StatusCodes.Status401Unauthorized);

    public static readonly Error PasswordMismatch =
        new("Auth.PasswordMismatch", "The provided passwords do not match.", StatusCodes.Status400BadRequest);

    public static readonly Error Unauthorized =
        new("Auth.Unauthorized", "You are not authorized to perform this action.", StatusCodes.Status401Unauthorized);

    public static readonly Error Forbidden =
        new("Auth.Forbidden", "You do not have permission to access this resource.", StatusCodes.Status403Forbidden);

    public static readonly Error EmailNotConfirmed =
        new("Auth.EmailNotConfirmed", "You must confirm your email before logging in.", StatusCodes.Status403Forbidden);

    public static readonly Error InvalidOtp =
        new("Auth.InvalidOtp", "The provided OTP is invalid or has expired.", StatusCodes.Status400BadRequest);

    public static readonly Error RegisterFailed =
        new("Auth.RegisterFailed", "Registration failed due to invalid data.", StatusCodes.Status400BadRequest);

    public static readonly Error UpdateFailed =
        new("Auth.UpdateFailed", "Failed to update user.", StatusCodes.Status400BadRequest);

    public static readonly Error DeleteFailed =
        new("Auth.DeleteFailed", "Failed to delete user.", StatusCodes.Status400BadRequest);

    public static readonly Error RoleAssignmentFailed =
        new("Auth.RoleAssignmentFailed", "Failed to assign role to user.", StatusCodes.Status400BadRequest);

    public static readonly Error EmailSendFailed =
        new("Auth.EmailSendFailed", "Failed to send email.", StatusCodes.Status500InternalServerError);

    public static readonly Error PasswordResetFailed =
        new("Auth.PasswordResetFailed", "Failed to reset password.", StatusCodes.Status400BadRequest);

    public static readonly Error EmailConfirmationFailed =
        new("Auth.EmailConfirmationFailed", "Failed to confirm email.", StatusCodes.Status400BadRequest);
}

