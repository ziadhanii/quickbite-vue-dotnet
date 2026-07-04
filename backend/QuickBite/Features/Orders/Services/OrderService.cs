namespace QuickBite.Features.Orders.Services;

public class OrderService(
    ApplicationDbContext context,
    TimeProvider timeProvider,
    ICurrentUser currentUser,
    ILogger<OrderService> logger) : IOrderService
{



    private static readonly IReadOnlyDictionary<OrderStatus, IReadOnlySet<OrderStatus>> AllowedTransitions =
        new Dictionary<OrderStatus, IReadOnlySet<OrderStatus>>
        {
            [OrderStatus.Pending] = new HashSet<OrderStatus> { OrderStatus.Confirmed, OrderStatus.Cancelled },
            [OrderStatus.Confirmed] = new HashSet<OrderStatus> { OrderStatus.Preparing, OrderStatus.Cancelled },
            [OrderStatus.Preparing] = new HashSet<OrderStatus> { OrderStatus.ReadyForPickup, OrderStatus.Cancelled },
            [OrderStatus.ReadyForPickup] = new HashSet<OrderStatus> { OrderStatus.Completed, OrderStatus.Cancelled },
            [OrderStatus.Completed] = new HashSet<OrderStatus>(),
            [OrderStatus.Cancelled] = new HashSet<OrderStatus>()
        };



    private static readonly IReadOnlySet<OrderStatus> TerminalStatuses =
        new HashSet<OrderStatus> { OrderStatus.Completed, OrderStatus.Cancelled };


    public async Task<Result<IEnumerable<OrderHeaderResponse>>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var query = context.OrderHeaders.AsNoTracking();

        if (!currentUser.IsInRole(Roles.Admin))
        {
            if (!currentUser.IsAuthenticated)
                return Result.Failure<IEnumerable<OrderHeaderResponse>>(OrderErrors.UnauthorizedAccess);

            query = query.Where(o => o.UserId == currentUser.UserId);
        }


        var orders = await query
            .OrderByDescending(o => o.Id)
            .AsSplitQuery()
            .Select(o => new OrderHeaderResponse(
                o.Id,
                o.PickupName,
                o.PickupPhoneNumber,
                o.PickupEmail,
                o.OrderDate,
                o.OrderTotal,
                o.Status,
                o.TotalItems,
                o.OrderDetails
                    .Select(od => new OrderDetailResponse(
                        od.Id,
                        od.MenuItemId,
                        od.ItemName,
                        od.MenuItem.Image,
                        od.Price,
                        od.Quantity,
                        od.Rating))
                    .ToList()))
            .ToListAsync(cancellationToken);

        return Result.Success(orders.AsEnumerable());
    }

    public async Task<Result<OrderHeaderResponse>> GetByIdAsync(int orderId,
        CancellationToken cancellationToken = default)
    {
        var query = context.OrderHeaders.AsNoTracking().Where(o => o.Id == orderId);

        if (!currentUser.IsInRole(Roles.Admin))
        {
            if (!currentUser.IsAuthenticated)
                return Result.Failure<OrderHeaderResponse>(OrderErrors.UnauthorizedAccess);

            query = query.Where(o => o.UserId == currentUser.UserId);
        }

        var order = await query
            .AsSplitQuery()
            .Select(o => new OrderHeaderResponse(
                o.Id,
                o.PickupName,
                o.PickupPhoneNumber,
                o.PickupEmail,
                o.OrderDate,
                o.OrderTotal,
                o.Status,
                o.TotalItems,
                o.OrderDetails
                    .Select(od => new OrderDetailResponse(
                        od.Id,
                        od.MenuItemId,
                        od.ItemName,
                        od.MenuItem.Image,
                        od.Price,
                        od.Quantity,
                        od.Rating))
                    .ToList()))
            .FirstOrDefaultAsync(cancellationToken);


        return order is null ? Result.Failure<OrderHeaderResponse>(OrderErrors.NotFound) : Result.Success(order);
    }


    public async Task<Result<OrderHeaderResponse>> CreateAsync(CreateOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!currentUser.IsAuthenticated)
            return Result.Failure<OrderHeaderResponse>(OrderErrors.UnauthorizedAccess);

        if (request.OrderItems.Count == 0)
            return Result.Failure<OrderHeaderResponse>(OrderErrors.EmptyOrder);

        var menuItemsResult = await ValidateAndLoadMenuItemsAsync(request.OrderItems, cancellationToken);
        if (menuItemsResult.IsFailure)
            return Result.Failure<OrderHeaderResponse>(menuItemsResult.Error);

        var menuItems = menuItemsResult.Value!;
        var orderDetails = BuildOrderDetails(request.OrderItems, menuItems);

        var order = new OrderHeader
        {
            PickupName = request.PickupName,
            PickupPhoneNumber = request.PickupPhoneNumber,
            PickupEmail = request.PickupEmail,
            OrderDate = timeProvider.GetUtcNow(),
            UserId = currentUser.UserId!,
            TotalItems = CalculateTotalItems(request.OrderItems),
            OrderTotal = CalculateOrderTotal(orderDetails),
            OrderDetails = orderDetails
        };

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            await context.OrderHeaders.AddAsync(order, cancellationToken);
            var saved = await context.SaveChangesAsync(cancellationToken);

            if (saved <= 0)
            {
                await transaction.RollbackAsync(cancellationToken);
                logger.LogError("SaveChanges returned 0 when creating order for user {UserId}", currentUser.UserId);
                return Result.Failure<OrderHeaderResponse>(OrderErrors.PersistenceFailed);
            }

            await transaction.CommitAsync(cancellationToken);
            logger.LogInformation("Order {OrderId} created successfully for user {UserId}", order.Id,
                currentUser.UserId);

            return Result.Success(MapToResponse(order));
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            logger.LogError(ex, "Transaction failed while creating order for user {UserId}", currentUser.UserId);
            return Result.Failure<OrderHeaderResponse>(OrderErrors.PersistenceFailed);
        }
    }

    public async Task<Result> UpdatePickupAsync(int orderId, UpdatePickupRequest request,
        CancellationToken cancellationToken = default)
    {
        var order = await context.OrderHeaders.FindAsync([orderId], cancellationToken);

        if (order is null)
            return Result.Failure(OrderErrors.NotFound);

        if (!currentUser.IsInRole(Roles.Admin) && order.UserId != currentUser.UserId)
        {
            logger.LogWarning("Unauthorized pickup update on order {OrderId} by user {UserId}", orderId,
                currentUser.UserId);
            return Result.Failure(OrderErrors.UnauthorizedAccess);
        }

        if (TerminalStatuses.Contains(order.Status))
            return Result.Failure(OrderErrors.OrderIsTerminal);

        ApplyPickupInformation(order, request);

        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Order {OrderId} pickup info updated by user {UserId}", orderId, currentUser.UserId);

        return Result.Success();
    }

    public async Task<Result> UpdateStatusAsync(int orderId, UpdateOrderStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        var order = await context.OrderHeaders.FindAsync([orderId], cancellationToken);

        if (order is null)
            return Result.Failure(OrderErrors.NotFound);

        if (!IsValidStatusTransition(order.Status, request.Status))
        {
            logger.LogWarning(
                "Invalid status transition from {Current} to {Next} on order {OrderId}",
                order.Status, request.Status, orderId);
            return Result.Failure(OrderErrors.InvalidStatusTransition);
        }

        var previous = order.Status;
        order.Status = request.Status;

        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Order {OrderId} status changed from {Previous} to {Next}",
            orderId, previous, order.Status);

        return Result.Success();
    }

    public async Task<Result> RateOrderDetailAsync(int orderDetailId, UpdateOrderRatingRequest request,
        CancellationToken cancellationToken = default)
    {
        var detail = await context.OrderDetails
            .AsNoTracking()
            .Where(od => od.Id == orderDetailId)
            .Select(od => new
            {
                od.Id,
                od.Rating,
                od.OrderHeader.UserId,
                od.OrderHeader.Status
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (detail is null)
            return Result.Failure(OrderErrors.OrderDetailNotFound);

        if (detail.UserId != currentUser.UserId)
            return Result.Failure(OrderErrors.UnauthorizedAccess);

        if (detail.Status != OrderStatus.Completed)
            return Result.Failure(OrderErrors.OrderNotCompletedForRating);

        if (detail.Rating.HasValue)
            return Result.Failure(OrderErrors.AlreadyRated);

        await context.OrderDetails
            .Where(od => od.Id == orderDetailId)
            .ExecuteUpdateAsync(setters => setters
                    .SetProperty(od => od.Rating, request.Rating)
                    .SetProperty(od => od.RatingDate, timeProvider.GetUtcNow()),
                cancellationToken);

        logger.LogInformation(
            "Order detail {OrderDetailId} rated {Rating} by user {UserId}",
            orderDetailId, request.Rating, currentUser.UserId);

        return Result.Success();
    }


    private static bool IsValidStatusTransition(OrderStatus current, OrderStatus next)
        => AllowedTransitions.TryGetValue(current, out var allowed) && allowed.Contains(next);

    private async Task<Result<IReadOnlyDictionary<int, MenuItem>>> ValidateAndLoadMenuItemsAsync(
        IEnumerable<CreateOrderItemRequest> items, CancellationToken cancellationToken)
    {
        var ids = items.Select(i => i.MenuItemId).ToHashSet();

        var menuItems = await context.MenuItems
            .Where(m => ids.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id, cancellationToken);

        return menuItems.Count != ids.Count
            ? Result.Failure<IReadOnlyDictionary<int, MenuItem>>(OrderErrors.MenuItemNotFound)
            : Result.Success<IReadOnlyDictionary<int, MenuItem>>(menuItems);
    }

    private static List<OrderDetail> BuildOrderDetails(
        IEnumerable<CreateOrderItemRequest> items,
        IReadOnlyDictionary<int, MenuItem> menuItems)
        => items.Select(item =>
        {
            var menuItem = menuItems[item.MenuItemId];
            return new OrderDetail
            {
                MenuItemId = menuItem.Id,
                MenuItem = menuItem,
                Quantity = item.Quantity,
                ItemName = menuItem.Name,
                Price = menuItem.Price
            };
        }).ToList();

    private static decimal CalculateOrderTotal(IEnumerable<OrderDetail> details)
        => details.Sum(od => od.Price * od.Quantity);

    private static int CalculateTotalItems(IEnumerable<CreateOrderItemRequest> items)
        => items.Sum(i => i.Quantity);

    private static void ApplyPickupInformation(OrderHeader order, UpdatePickupRequest request)
    {
        if (!string.IsNullOrWhiteSpace(request.PickupName))
            order.PickupName = request.PickupName;

        if (!string.IsNullOrWhiteSpace(request.PickupPhoneNumber))
            order.PickupPhoneNumber = request.PickupPhoneNumber;

        if (!string.IsNullOrWhiteSpace(request.PickupEmail))
            order.PickupEmail = request.PickupEmail;
    }




    private static OrderHeaderResponse MapToResponse(OrderHeader order) => new(
        order.Id,
        order.PickupName,
        order.PickupPhoneNumber,
        order.PickupEmail,
        order.OrderDate,
        order.OrderTotal,
        order.Status,
        order.TotalItems,
        order.OrderDetails
            .Select(od => new OrderDetailResponse(
                od.Id,
                od.MenuItemId,
                od.ItemName,
                od.MenuItem.Image,
                od.Price,
                od.Quantity,
                od.Rating))
            .ToList());
}
