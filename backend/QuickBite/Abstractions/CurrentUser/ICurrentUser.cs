namespace QuickBite.Abstractions.CurrentUser;

public interface ICurrentUser
{
    bool IsAuthenticated { get; }

    string? UserId { get; }

    IReadOnlyCollection<string> Roles { get; }

    bool IsInRole(string role);
}

