namespace QuickBite.Features.MenuItems.Errors;

public static class MenuItemErrors
{
    public static readonly Error NotFound =
        new("MenuItem.NotFound", "The menu item was not found.", StatusCodes.Status404NotFound);

    public static readonly Error DuplicatedName =
        new("MenuItem.DuplicatedName", "A menu item with this name already exists.", StatusCodes.Status409Conflict);

    public static readonly Error ImageRequired =
        new("MenuItem.ImageRequired", "An image is required for this menu item.", StatusCodes.Status400BadRequest);
}

