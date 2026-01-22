using Microsoft.EntityFrameworkCore;
using ClaudeDemo.Common;
using ClaudeDemo.Features.Auth;
using ClaudeDemo.Features.Menu;

namespace ClaudeDemo.Data;

public static class SeedData
{
    public static async Task InitializeAsync(AppDbContext db)
    {
        // Only seed if database is empty
        if (await db.Users.AnyAsync())
            return;

        // Seed admin user
        var adminPasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!");
        var admin = User.CreateWithHashedPassword(
            email: "admin@restaurant.com",
            passwordHash: adminPasswordHash,
            fullName: "Restaurant Admin",
            phone: "+234 800 000 0001",
            role: UserRole.Admin
        );
        db.Users.Add(admin);

        // Seed categories
        var mainDishes = Category.Create("Main Dishes", "Rice dishes and stews", 1);
        var grilledMeats = Category.Create("Grilled Meats", "Suya and grilled proteins", 2);
        var sidesSoups = Category.Create("Sides & Soups", "Soups and accompaniments", 3);
        var drinks = Category.Create("Drinks", "Beverages", 4);

        db.Categories.AddRange(mainDishes, grilledMeats, sidesSoups, drinks);
        await db.SaveChangesAsync();

        // Seed menu items - Main Dishes
        var menuItems = new List<MenuItem>
        {
            MenuItem.Create("Jollof Rice with Chicken", "Smoky party-style jollof rice served with grilled chicken", 2500m, mainDishes.Id),
            MenuItem.Create("Fried Rice with Beef", "Nigerian fried rice with tender beef strips and mixed vegetables", 2800m, mainDishes.Id),
            MenuItem.Create("Egusi Soup with Pounded Yam", "Rich melon seed soup with assorted meat, served with pounded yam", 3000m, mainDishes.Id),
            MenuItem.Create("Ofada Rice with Ayamase", "Local rice with spicy green pepper sauce and assorted proteins", 2200m, mainDishes.Id),

            // Grilled Meats
            MenuItem.Create("Suya (Beef Skewers)", "Spicy grilled beef skewers with suya spice and onions", 1500m, grilledMeats.Id),
            MenuItem.Create("Grilled Chicken", "Whole chicken marinated and grilled to perfection", 2000m, grilledMeats.Id),
            MenuItem.Create("Asun (Spicy Goat)", "Spicy grilled goat meat with peppers and onions", 2500m, grilledMeats.Id),

            // Sides & Soups
            MenuItem.Create("Pepper Soup", "Spicy meat soup with aromatic spices", 1800m, sidesSoups.Id),
            MenuItem.Create("Moi Moi", "Steamed bean pudding with eggs and fish", 500m, sidesSoups.Id),
            MenuItem.Create("Plantain (Fried)", "Sweet ripe plantains fried golden", 400m, sidesSoups.Id),

            // Drinks
            MenuItem.Create("Chapman", "Nigerian fruit cocktail with Angostura bitters", 800m, drinks.Id),
            MenuItem.Create("Zobo", "Hibiscus flower drink with ginger and pineapple", 500m, drinks.Id),
            MenuItem.Create("Palm Wine", "Fresh palm wine", 1000m, drinks.Id)
        };

        db.MenuItems.AddRange(menuItems);
        await db.SaveChangesAsync();
    }
}
