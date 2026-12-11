namespace SalesAnalyticsEngine;

/// <summary>
/// Represents one customer purchase.
/// </summary>
public class Order
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public bool IsDelivered { get; set; }
}
