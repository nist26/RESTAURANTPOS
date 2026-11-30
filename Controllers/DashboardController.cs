using Microsoft.AspNetCore.Mvc;

namespace RESTAURANTPOS.Controllers
{
    public class DashboardController : Controller
    {
        // GET: /Dashboard/Index
        [HttpGet]
        public IActionResult Dash()
        {
            return View();
        }
    }
}

