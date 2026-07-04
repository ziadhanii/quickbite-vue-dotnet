namespace QuickBite.Entities;

public class OrderHeader
{
    public int Id { get; set; }

    public string PickupName { get; set; } = string.Empty;

    public string PickupPhoneNumber { get; set; } = string.Empty;

    public string PickupEmail { get; set; } = string.Empty;

    public DateTimeOffset OrderDate { get; set; }

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    public decimal OrderTotal { get; set; } = decimal.Zero;

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public int TotalItems { get; set; }

    public ICollection<OrderDetail> OrderDetails { get; set; } = [];
}
