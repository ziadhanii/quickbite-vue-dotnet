
namespace QuickBite.Features.Auth.Requests;

public record UpdateProfileRequest(string FirstName, string LastName, IFormFile? Image);

