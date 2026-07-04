namespace QuickBite.Entities;

public class MenuItem
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string Category { get; set; } = string.Empty;

    public string? SpecialTag { get; set; }

    public decimal Price { get; set; }

    public string Image { get; set; } = string.Empty;

    public ICollection<OrderDetail> OrderDetails { get; set; } = [];
}
