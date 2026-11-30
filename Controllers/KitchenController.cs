using Microsoft.AspNetCore.Mvc;
using RESTAURANTPOS.Services;

namespace RESTAURANTPOS.Controllers
{
    public class KitchenController : Controller
    {
        private readonly OrderStore _store;
        public KitchenController(OrderStore store) { _store = store; }

        // KOT board: tickets for every order that is still in the kitchen workflow.
        [HttpGet]
        public IActionResult Index()
        {
            var tickets = _store.Snapshot()
                .Where(o => o.Status is "Pending" or "Preparing" or "Ready" or "Hold")
                .OrderBy(o => o.PlacedAt).ToList();
            return View(tickets);
        }

        // Printable Kitchen Order Ticket for one order.
        [HttpGet]
        public IActionResult Kot(string orderId)
        {
            var o = _store.Get(orderId);
            if (o == null) return RedirectToAction(nameof(Index));
            return View(o);
        }

        // Pending -> Preparing -> Ready
        [HttpPost]
        public IActionResult Advance(string orderId)
        {
            _store.Apply(orderId, "next");
            return RedirectToAction(nameof(Index));
        }
    }
}
