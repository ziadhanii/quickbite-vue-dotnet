namespace QuickBite.Abstractions;

public interface IEmailService
{
    Task<Result> SendEmailConfirmationAsync(string to, string token, CancellationToken cancellationToken = default);
    Task<Result> SendPasswordResetAsync(string to, string token, CancellationToken cancellationToken = default);
}

