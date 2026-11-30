using Microsoft.EntityFrameworkCore;
using RESTAURANTPOS.Models;

namespace RESTAURANTPOS.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<MenuEntry> MenuItems => Set<MenuEntry>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<MenuEntry>(e =>
            {
                e.ToTable("MenuItems");
                e.Property(x => x.Name).HasMaxLength(60).IsRequired();
                e.Property(x => x.Category).HasMaxLength(20).IsRequired();
                e.Property(x => x.Description).HasMaxLength(120);
                e.Property(x => x.Price).HasColumnType("decimal(10,2)");
                e.HasIndex(x => x.Name).IsUnique();

                e.HasData(
                    new MenuEntry { Id = 1, Name = "Veg Spring Rolls", Category = "starter", Veg = true, Price = 180, Description = "Crispy rolls with mixed vegetables" },
                    new MenuEntry { Id = 2, Name = "Chicken Seekh Kebab", Category = "starter", Veg = false, Price = 320, Description = "Grilled minced chicken skewers" },
                    new MenuEntry { Id = 3, Name = "Paneer Butter Masala", Category = "main", Veg = true, Price = 230, Description = "Cottage cheese in a rich tomato gravy" },
                    new MenuEntry { Id = 4, Name = "Butter Chicken", Category = "main", Veg = false, Price = 340, Description = "Classic creamy tomato chicken curry" },
                    new MenuEntry { Id = 5, Name = "Butter Naan", Category = "bread", Veg = true, Price = 70, Description = "Soft leavened bread with butter" },
                    new MenuEntry { Id = 6, Name = "Gulab Jamun", Category = "sweet", Veg = true, Price = 120, Description = "Milk dumplings in sugar syrup (2 pcs)" },
                    new MenuEntry { Id = 7, Name = "Masala Chaas", Category = "drinks", Veg = true, Price = 90, Description = "Spiced buttermilk, served chilled" },
                    new MenuEntry { Id = 8, Name = "Chicken Biryani", Category = "main", Veg = false, Price = 280, Description = "Fragrant rice layered with spiced chicken" });
            });
        }
    }
}