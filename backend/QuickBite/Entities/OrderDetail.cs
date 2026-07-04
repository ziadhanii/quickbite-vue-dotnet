namespace QuickBite.Entities;

public class OrderDetail
{
    public int Id { get; set; }

    public int OrderHeaderId { get; set; }
    public OrderHeader OrderHeader { get; set; } = null!;

    public int MenuItemId { get; set; }
    public MenuItem MenuItem { get; set; } = null!;

    public int Quantity { get; set; }

    public string ItemName { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int? Rating { get; set; }

    public DateTimeOffset? RatingDate { get; set; }
}
