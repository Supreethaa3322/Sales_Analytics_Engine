using SalesAnalyticsEngine;

// ---------------------------------------------------------------
// Sample data
// ---------------------------------------------------------------
List<Order> orders = new List<Order>
{
    new Order { OrderId = 101, CustomerName = "Anbu",   Category = "Electronics", TotalAmount = 1200.00m, IsDelivered = true },
    new Order { OrderId = 102, CustomerName = "Babu",   Category = "Books",       TotalAmount = 45.50m,   IsDelivered = true },
    new Order { OrderId = 103, CustomerName = "Chitra", Category = "Clothing",    TotalAmount = 150.00m,  IsDelivered = false },
    new Order { OrderId = 104, CustomerName = "Riyaz",  Category = "Electronics", TotalAmount = 350.00m,  IsDelivered = true },
    new Order { OrderId = 105, CustomerName = "David",  Category = "Electronics", TotalAmount = 800.00m,  IsDelivered = false },
    new Order { OrderId = 106, CustomerName = "Bavani", Category = "Clothing",    TotalAmount = 90.00m,   IsDelivered = true }
};

Console.WriteLine("===== E-Commerce Sales Analytics (LINQ) =====");

// ---------------------------------------------------------------
// Query 1: Which orders have been delivered?   (Where)
// ---------------------------------------------------------------
var deliveredOrders = orders.Where(o => o.IsDelivered);
PrintList("1. Delivered orders", deliveredOrders.Select(FormatOrder));

// ---------------------------------------------------------------
// Query 2: Which customers are still waiting for delivery?   (Where + Select)
// ---------------------------------------------------------------
var pendingCustomers = orders
    .Where(o => !o.IsDelivered)
    .Select(o => $"  {o.CustomerName} (Order #{o.OrderId})");
PrintList("2. Customers waiting for delivery", pendingCustomers);

// ---------------------------------------------------------------
// Query 3: How much revenue came from delivered orders?   (Where + Sum)
// ---------------------------------------------------------------
decimal deliveredRevenue = orders
    .Where(o => o.IsDelivered)
    .Sum(o => o.TotalAmount);
PrintValue("3. Revenue from delivered orders", deliveredRevenue.ToString("N2"));

// ---------------------------------------------------------------
// Query 4: High-value Electronics orders (above 500), biggest first.   (Where + OrderByDescending)
// ---------------------------------------------------------------
var highValueElectronics = orders
    .Where(o => o.Category == "Electronics" && o.TotalAmount > 500)
    .OrderByDescending(o => o.TotalAmount);
PrintList("4. High-value Electronics orders (> 500)", highValueElectronics.Select(FormatOrder));

// ---------------------------------------------------------------
// Query 5: Sales report per category.   (GroupBy + Count + Sum)
// ---------------------------------------------------------------
var categoryReport = orders
    .GroupBy(o => o.Category)
    .Select(g => new
    {
        Category = g.Key,
        OrderCount = g.Count(),
        Revenue = g.Sum(o => o.TotalAmount)
    })
    .OrderByDescending(c => c.Revenue);
PrintList("5. Sales report by category",
    categoryReport.Select(c => $"  {c.Category,-12}Orders: {c.OrderCount}   Revenue: {c.Revenue,10:N2}"));

// ---------------------------------------------------------------
// Query 6: Average order value.   (Average)
// ---------------------------------------------------------------
decimal averageOrderValue = orders.Average(o => o.TotalAmount);
PrintValue("6. Average order value", averageOrderValue.ToString("N2"));

// ---------------------------------------------------------------
// Query 7: The single biggest order.   (MaxBy)
// ---------------------------------------------------------------
Order biggestOrder = orders.MaxBy(o => o.TotalAmount)!;
PrintValue("7. Biggest order", FormatOrder(biggestOrder).Trim());

// ---------------------------------------------------------------
// Query 8: Top 3 orders by amount.   (OrderByDescending + Take)
// ---------------------------------------------------------------
var top3Orders = orders
    .OrderByDescending(o => o.TotalAmount)
    .Take(3);
PrintList("8. Top 3 orders", top3Orders.Select(FormatOrder));

// ---------------------------------------------------------------
// Query 9: Customers whose name starts with 'B'.   (Where + StartsWith)
// ---------------------------------------------------------------
var customersStartingWithB = orders
    .Where(o => o.CustomerName.StartsWith("B"))
    .Select(o => o.CustomerName);
PrintValue("9. Customers starting with 'B'", string.Join(", ", customersStartingWithB));

// ---------------------------------------------------------------
// Query 10: Yes/No checks.   (Any + All)
// ---------------------------------------------------------------
bool hasPendingElectronics = orders.Any(o => o.Category == "Electronics" && !o.IsDelivered);
bool allAmountsPositive = orders.All(o => o.TotalAmount > 0);
PrintValue("10. Any Electronics order still pending?", hasPendingElectronics.ToString());
PrintValue("    Are all order amounts positive?", allAmountsPositive.ToString());

// ---------------------------------------------------------------
// Query 11: Delivery status counts.   (Count with a condition)
// ---------------------------------------------------------------
int deliveredCount = orders.Count(o => o.IsDelivered);
int pendingCount = orders.Count(o => !o.IsDelivered);
PrintValue("11. Delivery status", $"Delivered: {deliveredCount}, Pending: {pendingCount}");

Console.WriteLine("\n===== End of Report =====");

// ---------------------------------------------------------------
// Small helper methods (no loops and no if statements are used anywhere).
// string.Join turns a LINQ result into printable text.
// ---------------------------------------------------------------
static string FormatOrder(Order o) =>
    $"  #{o.OrderId}  {o.CustomerName,-8}{o.Category,-13}{o.TotalAmount,10:N2}";

static void PrintList(string title, IEnumerable<string> lines) =>
    Console.WriteLine($"\n{title}\n{string.Join(Environment.NewLine, lines)}");

static void PrintValue(string title, string value) =>
    Console.WriteLine($"\n{title}\n  {value}");
