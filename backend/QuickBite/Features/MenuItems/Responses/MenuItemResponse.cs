namespace QuickBite.Features.MenuItems.Responses;











public record MenuItemResponse(
    int Id,
    string Name,
    string? Description,
    string Category,
    string? SpecialTag,
    decimal Price,
    string Image,
    double? Rating
);

