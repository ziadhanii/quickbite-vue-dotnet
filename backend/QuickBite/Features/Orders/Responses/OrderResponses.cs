namespace QuickBite.Features.Orders.Responses;

public record OrderHeaderResponse(
    int Id,
    string PickupName,
    string PickupPhoneNumber,
    string PickupEmail,
    DateTimeOffset OrderDate,
    decimal OrderTotal,
    OrderStatus Status,
    int TotalItems,
    IReadOnlyList<OrderDetailResponse> OrderDetails
);

public record OrderDetailResponse(
    int Id,
    int MenuItemId,
    string ItemName,
    string Image,
    decimal Price,
    int Quantity,
    int? Rating
);
