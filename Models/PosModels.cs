namespace RESTAURANTPOS.Models;

public class OrderItem
{
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int Qty { get; set; }
    public bool Veg { get; set; } = true;
}

public class TimelineEntry
{
    public string Label { get; set; } = "";
    public DateTime At { get; set; }
}

public class PosOrder
{
    public string Id { get; set; } = "";
    public string Type { get; set; } = "dinein";          // dinein | takeaway | delivery
    public string? Table { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerPhone { get; set; }
    public string? Address { get; set; }
    public string? RiderName { get; set; }
    public string? RiderPhone { get; set; }
    public string Status { get; set; } = "Pending";       // Pending | Preparing | Ready | Served | Hold | Billing | Cancelled
    public string? StatusBeforeHold { get; set; }
    public decimal DiscountPercent { get; set; }
    public string? BillNo { get; set; }
    public string? PaymentMethod { get; set; }
    public decimal AmountReceived { get; set; }
    public DateTime? PaidAt { get; set; }
    public DateTime PlacedAt { get; set; }
    public List<OrderItem> Items { get; set; } = new();
    public List<TimelineEntry> Timeline { get; set; } = new();

    public decimal Subtotal => Items.Sum(i => i.Price * i.Qty);
    public decimal Discount => Math.Round(Subtotal * DiscountPercent / 100m, 2);
    public decimal Tax => Math.Round((Subtotal - Discount) * 0.05m, 2);
    public decimal Total => Subtotal - Discount + Tax;
    public int ItemCount => Items.Sum(i => i.Qty);
    public bool IsActive => Status != "Paid" && Status != "Cancelled";   // Billing stays active: the table is busy until paid
    public string TypeLabel => Type switch { "takeaway" => "Takeaway", "delivery" => "Delivery", _ => "Dine-in" };
}

public class MenuEntry
{
    public int Id { get; set; }
    public bool Available { get; set; } = true;
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public bool Veg { get; set; } = true;
    public decimal Price { get; set; }
    public string Description { get; set; } = "";
}

public class CartLine
{
    public string Name { get; set; } = "";
    public int Qty { get; set; }
}

public class PlaceOrderRequest
{
    public string? OrderId { get; set; }                  // set when adding items to an existing order
    public string OrderType { get; set; } = "dinein";
    public string? Table { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerPhone { get; set; }
    public string? Address { get; set; }
    public string? RiderName { get; set; }
    public string? RiderPhone { get; set; }
    public List<CartLine> Items { get; set; } = new();
}

public class TableView
{
    public string Name { get; set; } = "";
    public string State { get; set; } = "available";      // available | occupied | reserved
    public string? Note { get; set; }
    public PosOrder? Order { get; set; }
}

public class BoardViewModel
{
    public List<TableView> Tables { get; set; } = new();
    public List<PosOrder> Others { get; set; } = new();   // takeaway + delivery
}
