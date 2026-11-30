using Microsoft.AspNetCore.Mvc;
using RESTAURANTPOS.Models;
using RESTAURANTPOS.Services;

namespace RESTAURANTPOS.Controllers
{
    public class MenuManagementController : Controller
    {
        [HttpGet]
        public IActionResult Index() => View(MenuCatalog.All().OrderBy(m => Array.IndexOf(MenuCatalog.Categories, m.Category)).ThenBy(m => m.Name).ToList());

        // id omitted = add a new item
        [HttpGet]
        public IActionResult Edit(int id = 0)
        {
            var item = id == 0 ? new MenuEntry() : MenuCatalog.Get(id);
            if (item == null) return RedirectToAction(nameof(Index));
            return View(item);
        }

        [HttpPost]
        public IActionResult Save(MenuEntry item)
        {
            var error = MenuCatalog.Save(item);
            if (error != null)
            {
                ViewData["Error"] = error;
                return View("Edit", item);
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Toggle(int id) { MenuCatalog.Toggle(id); return RedirectToAction(nameof(Index)); }

        [HttpPost]
        public IActionResult Delete(int id) { MenuCatalog.Delete(id); return RedirectToAction(nameof(Index)); }
    }
}
