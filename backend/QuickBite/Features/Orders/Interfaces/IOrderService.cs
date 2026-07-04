namespace QuickBite.Features.Orders.Interfaces;

public interface IOrderService
{
    Task<Result<IEnumerable<OrderHeaderResponse>>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Result<OrderHeaderResponse>> GetByIdAsync(int orderId, CancellationToken cancellationToken = default);

    Task<Result<OrderHeaderResponse>> CreateAsync(CreateOrderRequest request,
        CancellationToken cancellationToken = default);

    Task<Result> UpdatePickupAsync(int orderId, UpdatePickupRequest request,
        CancellationToken cancellationToken = default);

    Task<Result> UpdateStatusAsync(int orderId, UpdateOrderStatusRequest request,
        CancellationToken cancellationToken = default);

    Task<Result> RateOrderDetailAsync(int orderDetailId, UpdateOrderRatingRequest request,
        CancellationToken cancellationToken = default);
}
