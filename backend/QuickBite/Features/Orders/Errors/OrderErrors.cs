
namespace QuickBite.Features.Orders.Errors;

public static class OrderErrors
{
    public static readonly Error NotFound = new(
        "Order.NotFound",
        "The order was not found.",
        StatusCodes.Status404NotFound
    );

    public static readonly Error OrderDetailNotFound = new(
        "OrderDetail.NotFound",
        "The order detail was not found.",
        StatusCodes.Status404NotFound
    );

    public static readonly Error UnauthorizedAccess = new(
        "Order.UnauthorizedAccess",
        "You do not have permission to access this order.",
        StatusCodes.Status403Forbidden
    );

    public static readonly Error InvalidStatusTransition = new(
        "Order.InvalidStatusTransition",
        "The requested status transition is not allowed.",
        StatusCodes.Status400BadRequest
    );

    public static readonly Error MenuItemNotFound = new(
        "Order.MenuItemNotFound",
        "One or more menu items in the order were not found.",
        StatusCodes.Status400BadRequest
    );

    public static readonly Error OrderNotCompletedForRating = new(
        "Order.NotCompletedForRating",
        "You can only rate items for an order that is completed.",
        StatusCodes.Status400BadRequest
    );

    public static readonly Error EmptyOrder = new(
        "Order.Empty",
        "An order must contain at least one item.",
        StatusCodes.Status400BadRequest
    );

    public static readonly Error AlreadyRated = new(
        "Order.AlreadyRated",
        "This order item has already been rated.",
        StatusCodes.Status400BadRequest
    );

    public static readonly Error PersistenceFailed = new(
        "Order.PersistenceFailed",
        "An error occurred while saving the order.",
        StatusCodes.Status500InternalServerError
    );

    public static readonly Error OrderIsTerminal = new(
        "Order.IsTerminal",
        "This order is completed or cancelled and can no longer be modified.",
        StatusCodes.Status409Conflict
    );
}

