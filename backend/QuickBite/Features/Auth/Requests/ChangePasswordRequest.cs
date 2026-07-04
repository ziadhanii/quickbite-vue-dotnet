namespace QuickBite.Features.Auth.Requests;

public record ChangePasswordRequest(string CurrentPassword, string NewPassword);

