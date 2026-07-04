namespace QuickBite.Infrastructure.Email;

public class EmailService(ILogger<EmailService> logger, IWebHostEnvironment env) : IEmailService
{
    public async Task<Result> SendEmailConfirmationAsync(string to, string token,
        CancellationToken cancellationToken = default)
    {
        var templatePath = Path.Combine(env.ContentRootPath, "Infrastructure", "Email", "Templates",
            "EmailConfirmation.html");
        return await SendTemplatedEmailAsync(to, "Confirm your email", templatePath, token, cancellationToken);
    }

    public async Task<Result> SendPasswordResetAsync(string to, string token,
        CancellationToken cancellationToken = default)
    {
        var templatePath = Path.Combine(env.ContentRootPath, "Infrastructure", "Email", "Templates",
            "PasswordReset.html");
        return await SendTemplatedEmailAsync(to, "Password Reset Request", templatePath, token, cancellationToken);
    }

    private async Task<Result> SendTemplatedEmailAsync(string to, string subject, string templatePath, string token,
        CancellationToken cancellationToken)
    {
        try
        {
            if (!File.Exists(templatePath))
            {
                logger.LogError("Email template not found at {TemplatePath}", templatePath);
                return Result.Failure(new Error("Email.TemplateNotFound", "Email template not found.",
                    StatusCodes.Status500InternalServerError));
            }

            var body = await File.ReadAllTextAsync(templatePath, cancellationToken);
            body = body.Replace("{{Token}}", token);

            logger.LogInformation("--- MOCK EMAIL SENDER ---");
            logger.LogInformation("To: {To}", to);
            logger.LogInformation("Subject: {Subject}", subject);
            logger.LogInformation("Body: [HTML Email of length {Length}]", body.Length);
            logger.LogInformation("-------------------------");

            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to prepare or send email to {To}", to);
            return Result.Failure(new Error("Email.SendFailed", "Failed to send email.",
                StatusCodes.Status500InternalServerError));
        }
    }
}