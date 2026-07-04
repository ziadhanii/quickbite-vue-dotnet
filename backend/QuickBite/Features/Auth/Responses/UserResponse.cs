namespace QuickBite.Features.Auth.Responses;

public record UserResponse(string Id, string Email, string FirstName, string LastName, string? ImageUrl, IEnumerable<string> Roles, DateTime CreatedOn);

