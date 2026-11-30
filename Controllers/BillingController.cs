using Microsoft.AspNetCore.Mvc;
using RESTAURANTPOS.Services;

namespace RESTAURANTPOS.Controllers
{
    public class BillingController : Controller
    {
        private readonly OrderStore _store;
        public BillingController(OrderStore store) { _store = store; }

        // Orders waiting for payment, orders that can be billed, and today's paid bills.
        [HttpGet]
        public IActionResult Index() => View(_store.Snapshot());

        // Bill screen (payment form) or receipt, depending on the order status.
        [HttpGet]
        public IActionResult Bill(string orderId)
        {
            var o = _store.Get(orderId);
            if (o == null || (o.Status != "Billing" && o.Status != "Paid")) return RedirectToAction(nameof(Index));
            return View(o);
        }

        [HttpPost]
        public IActionResult Generate(string orderId)
        {
            return _store.Apply(orderId, "billing")
                ? RedirectToAction(nameof(Bill), new { orderId })
                : RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Pay(string orderId, decimal discount, string method, decimal received)
        {
            var error = _store.Pay(orderId, discount, method, received);
            if (error != null) TempData["Error"] = error;
            return RedirectToAction(nameof(Bill), new { orderId });
        }

        // Paid and cancelled orders.
        [HttpGet]
        public IActionResult History() => View(_store.Snapshot());
    }
}
