namespace QuickBite.Features.MenuItems.Requests;









public record CreateMenuItemRequest(
    string Name,
    string? Description,
    string Category,
    string? SpecialTag,
    decimal Price,
    IFormFile Image
);

