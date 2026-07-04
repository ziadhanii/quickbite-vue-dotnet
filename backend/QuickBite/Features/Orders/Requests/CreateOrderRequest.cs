namespace QuickBite.Features.Orders.Requests;

public record CreateOrderRequest(
    string PickupName,
    string PickupPhoneNumber,
    string PickupEmail,
    List<CreateOrderItemRequest> OrderItems
);

public record CreateOrderItemRequest(
    int MenuItemId,
    int Quantity
);
