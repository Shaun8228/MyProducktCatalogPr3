using Microsoft.AspNetCore.Identity;
using ProductCatalogMVC.Models;

namespace ProductCatalogMVC.Data
{
    public static class DbInitializer
    {
        public static void Seed(CatalogDbContext context)
        {
            if (context.Categories.Any())
                return;

            var electronics = new Category { Title = "Электроника", Note = "Бытовая и компьютерная техника" };
            var office = new Category { Title = "Канцтовары", Note = "Товары для офиса и учебы" };

            context.Categories.AddRange(electronics, office);
            context.SaveChanges();

            context.Products.AddRange(
                new Product { Name = "Ноутбук Lenovo IdeaPad", Price = 54990, Stock = 8, CategoryId = electronics.Id },
                new Product { Name = "Мышь беспроводная Logitech", Price = 1890, Stock = 25, CategoryId = electronics.Id },
                new Product { Name = "Бумага А4 500 листов", Price = 450, Stock = 120, CategoryId = office.Id },
                new Product { Name = "Ручка шариковая синяя", Price = 35, Stock = 300, CategoryId = office.Id }
            );
            context.SaveChanges();
        }

        public static async Task SeedUsersAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new IdentityRole("Admin"));

            if (!await roleManager.RoleExistsAsync("User"))
                await roleManager.CreateAsync(new IdentityRole("User"));

            // Администратор
            if (await userManager.FindByEmailAsync("admin@catalog.ru") == null)
            {
                var admin = new IdentityUser
                {
                    UserName = "admin@catalog.ru",
                    Email = "admin@catalog.ru",
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(admin, "Admin123!");
                await userManager.AddToRoleAsync(admin, "Admin");
            }

            // Обычный пользователь
            if (await userManager.FindByEmailAsync("user@catalog.ru") == null)
            {
                var user = new IdentityUser
                {
                    UserName = "user@catalog.ru",
                    Email = "user@catalog.ru",
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(user, "User123!");
                await userManager.AddToRoleAsync(user, "User");
            }
        }
    }
}