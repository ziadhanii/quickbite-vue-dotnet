namespace QuickBite.Features.MenuItems.Requests;









public record UpdateMenuItemRequest(
    string Name,
    string? Description,
    string Category,
    string? SpecialTag,
    decimal Price,
    IFormFile? Image
);

