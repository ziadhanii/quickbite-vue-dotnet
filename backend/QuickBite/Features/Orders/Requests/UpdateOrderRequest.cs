namespace QuickBite.Features.Orders.Requests;

public record UpdatePickupRequest(
    string? PickupName,
    string? PickupPhoneNumber,
    string? PickupEmail
);

public record UpdateOrderStatusRequest(
    OrderStatus Status
);
