using Microsoft.AspNetCore.Mvc;
using RESTAURANTPOS.Models;
using RESTAURANTPOS.Services;

namespace RESTAURANTPOS.Controllers
{
    public class OrderManagementController : Controller
    {
        private readonly OrderStore _store;

        public OrderManagementController(OrderStore store)
        {
            _store = store;
        }

        // Board: all tables + takeaway/delivery orders that are still active.
        [HttpGet]
        public IActionResult Order() => View(_store.Board());

        // Full description of one order and the actions a waiter can take.
        [HttpGet]
        public IActionResult Orderdetails(string orderId)
        {
            var order = _store.Get(orderId);
            if (order == null) return RedirectToAction(nameof(Order));
            return View(order);
        }

        [HttpGet]
        public IActionResult Neworder() => View();

        [HttpGet]
        public IActionResult Selecttable() => View(_store.Board());

        // Takeaway / delivery: ask for customer details before the menu.
        [HttpGet]
        public IActionResult Customerinfo(string? orderType)
        {
            ViewData["OrderType"] = orderType == "delivery" ? "delivery" : "takeaway";
            return View();
        }

        // Pick menu items. With orderId it adds items to an existing order.
        [HttpGet]
        public IActionResult Menu(string? orderType, string? table, string? orderId)
        {
            var existing = string.IsNullOrEmpty(orderId) ? null : _store.Get(orderId);
            if (existing != null)
            {
                orderType = existing.Type;
                table = existing.Table;
            }
            ViewData["OrderType"] = orderType ?? "dinein";
            ViewData["Table"] = table;
            return View(MenuCatalog.Available());
        }

        // Called by Menu.js. Creates a new order, or adds items when OrderId is set.
        [HttpPost]
        public IActionResult PlaceOrder([FromBody] PlaceOrderRequest req)
        {
            var (order, error) = _store.Place(req);
            if (order == null) return BadRequest(new { ok = false, error });
            return Json(new { ok = true, redirect = Url.Action(nameof(Orderdetails), new { orderId = order.Id }) });
        }

        // op = next | hold | billing | cancel
        [HttpPost]
        public IActionResult UpdateStatus(string orderId, string op)
        {
            _store.Apply(orderId, op);
            if (op == "billing") return RedirectToAction("Bill", "Billing", new { orderId });
            if (op == "cancel") return RedirectToAction(nameof(Order));
            return RedirectToAction(nameof(Orderdetails), new { orderId });
        }
    }
}
