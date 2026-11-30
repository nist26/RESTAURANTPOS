using Microsoft.EntityFrameworkCore;
using RESTAURANTPOS.Data;
using RESTAURANTPOS.Models;

namespace RESTAURANTPOS.Services
{
    public class MenuService
    {
        private readonly AppDbContext _db;
        public MenuService(AppDbContext db) { _db = db; }

        public List<MenuEntry> All() => _db.MenuItems.AsNoTracking().OrderBy(m => m.Name).ToList();
        public List<MenuEntry> Available() => _db.MenuItems.AsNoTracking().Where(m => m.Available).OrderBy(m => m.Name).ToList();
        public MenuEntry? Get(int id) => _db.MenuItems.AsNoTracking().FirstOrDefault(m => m.Id == id);

        // Add (Id == 0) or update. Returns an error message, or null when saved.
        public string? Save(MenuEntry e)
        {
            e.Name = (e.Name ?? "").Trim();
            e.Description = e.Description ?? "";
            if (e.Name.Length == 0) return "Item name is required.";
            if (e.Price <= 0 || e.Price > 100000) return "Enter a price greater than 0.";
            if (!MenuCatalog.Categories.Contains(e.Category)) return "Choose a category.";
            if (_db.MenuItems.Any(x => x.Id != e.Id && x.Name == e.Name)) return "An item with this name already exists.";

            if (e.Id == 0)
            {
                _db.MenuItems.Add(e);
            }
            else
            {
                var cur = _db.MenuItems.FirstOrDefault(x => x.Id == e.Id);
                if (cur == null) return "Item not found.";
                cur.Name = e.Name; cur.Category = e.Category; cur.Veg = e.Veg;
                cur.Price = e.Price; cur.Description = e.Description; cur.Available = e.Available;
            }
            _db.SaveChanges();
            return null;
        }

        public void Toggle(int id)
        {
            var x = _db.MenuItems.Find(id);
            if (x != null) { x.Available = !x.Available; _db.SaveChanges(); }
        }

        public void Delete(int id)
        {
            var x = _db.MenuItems.Find(id);
            if (x != null) { _db.MenuItems.Remove(x); _db.SaveChanges(); }
        }
    }
}