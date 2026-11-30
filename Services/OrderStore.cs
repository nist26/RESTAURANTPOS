using RESTAURANTPOS.Models;

namespace RESTAURANTPOS.Services;

public static class MenuCatalog
{
    public static readonly string[] Categories = { "starter", "main", "bread", "sweet", "drinks" };
    public static string Label(string c) => c switch { "starter" => "Starter", "main" => "Main Course", "bread" => "Bread", "sweet" => "Sweet", "drinks" => "Drinks", _ => c };



    // In-memory store (lost on restart). Swap for EF Core / SQL later:
    // keep these method signatures and the controller will not need to change.
    public class OrderStore
    {
        public static readonly string[] Flow = { "Pending", "Preparing", "Ready", "Served" };
        private static readonly string[] TableNames = { "T-01", "T-02", "T-03", "T-04", "T-05", "T-06", "T-07", "T-08" };
        private static readonly Dictionary<string, string> Reserved = new() { { "T-04", "Reserved 8:30 PM" } };

        private readonly object _lock = new();
        private readonly List<PosOrder> _orders = new();
        private int _next = 2001;
        private int _nextBill = 5001;

        public BoardViewModel Board()
        {
            lock (_lock)
            {
                var vm = new BoardViewModel();
                foreach (var t in TableNames)
                {
                    var o = _orders.FirstOrDefault(x => x.IsActive && x.Type == "dinein" && x.Table == t);
                    vm.Tables.Add(new TableView
                    {
                        Name = t,
                        Order = o,
                        State = o != null ? "occupied" : Reserved.ContainsKey(t) ? "reserved" : "available",
                        Note = Reserved.TryGetValue(t, out var n) ? n : null
                    });
                }
                vm.Others = _orders.Where(x => x.IsActive && x.Type != "dinein").OrderByDescending(x => x.PlacedAt).ToList();
                return vm;
            }
        }

        public List<PosOrder> Snapshot() { lock (_lock) return _orders.ToList(); }

        public PosOrder? Get(string? id)
        {
            lock (_lock) { return _orders.FirstOrDefault(x => x.Id == id); }
        }

        private static List<OrderItem> Resolve(List<CartLine>? lines)
        {
            var result = new List<OrderItem>();
            foreach (var l in lines ?? new List<CartLine>())
            {
                var m = MenuCatalog.Available().FirstOrDefault(x => x.Name == l.Name);   // price always comes from the server menu
                if (m == null || l.Qty <= 0) continue;
                var existing = result.FirstOrDefault(x => x.Name == m.Name);
                if (existing != null) existing.Qty = Math.Min(existing.Qty + l.Qty, 50);
                else result.Add(new OrderItem { Name = m.Name, Price = m.Price, Veg = m.Veg, Qty = Math.Min(l.Qty, 50) });
            }
            return result;
        }

        public (PosOrder? Order, string? Error) Place(PlaceOrderRequest r)
        {
            var items = Resolve(r.Items);
            if (items.Count == 0) return (null, "Add at least one item first.");

            lock (_lock)
            {
                var now = DateTime.Now;
                if (!string.IsNullOrEmpty(r.OrderId))
                {
                    var ex = _orders.FirstOrDefault(x => x.Id == r.OrderId && x.IsActive);
                    if (ex == null) return (null, "That order is closed or does not exist.");
                    if (ex.Status == "Billing") return (null, "This order is already with billing. Items can no longer be added.");
                    foreach (var i in items)
                    {
                        var m = ex.Items.FirstOrDefault(x => x.Name == i.Name);
                        if (m != null) m.Qty += i.Qty; else ex.Items.Add(i);
                    }
                    ex.Timeline.Add(new TimelineEntry { Label = "Items added", At = now });
                    return (ex, null);
                }

                var type = r.OrderType == "takeaway" || r.OrderType == "delivery" ? r.OrderType : "dinein";
                if (type == "dinein")
                {
                    var table = r.Table ?? "";
                    if (!TableNames.Contains(table)) return (null, "Select a table first.");
                    if (Reserved.ContainsKey(table)) return (null, "That table is reserved.");
                    if (_orders.Any(x => x.IsActive && x.Type == "dinein" && x.Table == table))
                        return (null, "That table already has an open order.");
                }

                var o = new PosOrder
                {
                    Id = "ORD-" + _next++,
                    Type = type,
                    Table = type == "dinein" ? r.Table : null,
                    CustomerName = r.CustomerName,
                    CustomerPhone = r.CustomerPhone,
                    Address = r.Address,
                    RiderName = r.RiderName,
                    RiderPhone = r.RiderPhone,
                    PlacedAt = now,
                    Items = items
                };
                o.Timeline.Add(new TimelineEntry { Label = "Order placed", At = now });
                o.Timeline.Add(new TimelineEntry { Label = "Sent to kitchen", At = now });
                _orders.Add(o);
                return (o, null);
            }
        }

        // Take payment for an order that is in Billing. Returns an error message, or null when paid.
        public string? Pay(string? id, decimal discount, string? method, decimal received)
        {
            lock (_lock)
            {
                var o = _orders.FirstOrDefault(x => x.Id == id);
                if (o == null || o.Status != "Billing") return "This order is not waiting for payment.";
                if (discount < 0 || discount > 100) return "Discount must be between 0 and 100.";
                if (method != "Cash" && method != "Card" && method != "UPI") return "Choose a payment method.";
                o.DiscountPercent = discount;
                if (method == "Cash" && received < o.Total) { o.DiscountPercent = 0; return "Cash received is less than the total."; }
                o.PaymentMethod = method;
                o.AmountReceived = method == "Cash" ? received : o.Total;
                o.BillNo = "BILL-" + _nextBill++;
                o.PaidAt = DateTime.Now;
                o.Status = "Paid";
                o.Timeline.Add(new TimelineEntry { Label = "Paid by " + method, At = o.PaidAt.Value });
                return null;
            }
        }

        // op: next | hold | billing | cancel
        public bool Apply(string? id, string? op)
        {
            lock (_lock)
            {
                var o = _orders.FirstOrDefault(x => x.Id == id);
                if (o == null || !o.IsActive) return false;
                var now = DateTime.Now;
                switch (op)
                {
                    case "next":
                        var i = Array.IndexOf(Flow, o.Status);
                        if (i < 0 || i >= Flow.Length - 1) return false;
                        o.Status = Flow[i + 1];
                        o.Timeline.Add(new TimelineEntry { Label = o.Status, At = now });
                        return true;
                    case "hold":
                        if (o.Status == "Hold")
                        {
                            o.Status = o.StatusBeforeHold ?? "Pending";
                            o.Timeline.Add(new TimelineEntry { Label = "Resumed", At = now });
                        }
                        else if (o.Status != "Served")
                        {
                            o.StatusBeforeHold = o.Status;
                            o.Status = "Hold";
                            o.Timeline.Add(new TimelineEntry { Label = "Put on hold", At = now });
                        }
                        else return false;
                        return true;
                    case "billing":
                        if (o.Status != "Ready" && o.Status != "Served") return false;
                        o.Status = "Billing";
                        o.Timeline.Add(new TimelineEntry { Label = "Sent to billing", At = now });
                        return true;
                    case "cancel":
                        o.Status = "Cancelled";
                        o.Timeline.Add(new TimelineEntry { Label = "Cancelled", At = now });
                        return true;
                }
                return false;
            }
        }
    }
}