using Microsoft.EntityFrameworkCore;
using CafeRestaurant.Models;

namespace CafeRestaurant.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<MenuItem> MenuItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Seed data could go here
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Drinks", DisplayOrder = 1 },
                new Category { Id = 2, Name = "Food", DisplayOrder = 2 },
                new Category { Id = 3, Name = "Desserts", DisplayOrder = 3 }
            );

            modelBuilder.Entity<MenuItem>().HasData(
                new MenuItem { Id = 1, Name = "Cappuccino", Description = "Rich espresso with steamed milk and foam", Price = 3.99m, CategoryId = 1, ImageUrl = "/images/cappuccino.jpg" },
                new MenuItem { Id = 2, Name = "Croissant", Description = "Buttery, flaky pastry", Price = 2.99m, CategoryId = 2, ImageUrl = "/images/croissant.jpg" },
                new MenuItem { Id = 3, Name = "Latte", Description = "Espresso with a lot of steamed milk", Price = 4.29m, CategoryId = 1, ImageUrl = "/images/latte.jpg" },
                new MenuItem { Id = 4, Name = "Avocado Toast", Description = "Sourdough bread with avocado, cherry tomatoes, and feta", Price = 8.99m, CategoryId = 2, ImageUrl = "/images/avocado-toast.jpg" },
                new MenuItem { Id = 5, Name = "Iced Coffee", Description = "Chilled coffee with milk and sweetener", Price = 3.49m, CategoryId = 1, ImageUrl = "/images/iced-coffee.jpg" },
                new MenuItem { Id = 6, Name = "Chocolate Chip Cookie", Description = "Freshly baked with dark chocolate chips", Price = 2.49m, CategoryId = 3, ImageUrl = "/images/cookie.jpg" },
                new MenuItem { Id = 7, Name = "Tiramisu", Description = "Classic Italian dessert with coffee-soaked ladyfingers and mascarpone", Price = 5.99m, CategoryId = 3, ImageUrl = "/images/tiramisu.jpg" },
                new MenuItem { Id = 8, Name = "Chocolate Lava Cake", Description = "Warm chocolate cake with a molten center, served with vanilla ice cream", Price = 6.99m, CategoryId = 3, ImageUrl = "/images/lava-cake.jpg" },
                new MenuItem { Id = 9, Name = "Cheesecake", Description = "Creamy New York-style cheesecake with berry compote", Price = 5.49m, CategoryId = 3, ImageUrl = "/images/cheesecake.jpg" },
                new MenuItem { Id = 10, Name = "Crème Brûlée", Description = "Rich custard base topped with a layer of hardened caramelized sugar", Price = 6.49m, CategoryId = 3, ImageUrl = "/images/creme-brulee.jpg" },
                new MenuItem { Id = 11, Name = "Eggs Benedict", Description = "English muffin topped with Canadian bacon, poached eggs, and hollandaise sauce", Price = 12.99m, CategoryId = 2, ImageUrl = "/images/eggs-benedict.jpg" },
                new MenuItem { Id = 12, Name = "Avocado & Feta Toast", Description = "Sourdough bread with smashed avocado, feta, cherry tomatoes, and balsamic glaze", Price = 9.99m, CategoryId = 2, ImageUrl = "/images/avocado-toast.jpg" },
                new MenuItem { Id = 13, Name = "Breakfast Burrito", Description = "Scrambled eggs, black beans, cheese, and salsa wrapped in a flour tortilla", Price = 10.49m, CategoryId = 2, ImageUrl = "/images/breakfast-burrito.jpg" },
                new MenuItem { Id = 14, Name = "Pancake Stack", Description = "Fluffy buttermilk pancakes with maple syrup and butter", Price = 8.99m, CategoryId = 2, ImageUrl = "/images/pancakes.jpg" },
                new MenuItem { Id = 15, Name = "Greek Yogurt Parfait", Description = "Greek yogurt with granola, fresh berries, and honey", Price = 7.49m, CategoryId = 2, ImageUrl = "/images/yogurt-parfait.jpg" }
            );
        }
    }
}
