namespace QuickBite.Features.Auth.Requests;

public record ConfirmEmailRequest(string Email, string Token);

