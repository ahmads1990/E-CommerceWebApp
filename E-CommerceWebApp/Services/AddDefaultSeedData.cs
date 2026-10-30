using System.Security.Claims;
using E_CommerceWebApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceWebApp.Services
{
    public static class AddDefaultSeedData
    {
        public static async Task AddSeedDefaultUser(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDBContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            if (dbContext.Database.IsRelational())
            {
                await dbContext.Database.MigrateAsync();
            }

            // 1. Demo Admin Account
            var adminEmail = "admin@managment.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail)
                            ?? await userManager.FindByNameAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    PhoneNumber = "0312345678",
                    FirstName = "Haruka",
                    LastName = "Tanaka"
                };
                var result = await userManager.CreateAsync(adminUser, "AdminPassword99*");
                if (result.Succeeded)
                {
                    await userManager.AddClaimAsync(adminUser, new Claim(CustomClaims.IsAdmin, "admin"));
                }
            }
            else
            {
                var claims = await userManager.GetClaimsAsync(adminUser);
                if (!claims.Any(c => c.Type == CustomClaims.IsAdmin))
                {
                    await userManager.AddClaimAsync(adminUser, new Claim(CustomClaims.IsAdmin, "admin"));
                }
            }

            // 2. Demo Shopper Account
            var shopperEmail = "shopper@oyatsu.jp";
            var shopperUser = await userManager.FindByEmailAsync(shopperEmail)
                              ?? await userManager.FindByNameAsync(shopperEmail);

            if (shopperUser == null)
            {
                shopperUser = new ApplicationUser
                {
                    UserName = shopperEmail,
                    Email = shopperEmail,
                    EmailConfirmed = true,
                    PhoneNumber = "08098765432",
                    FirstName = "Kenji",
                    LastName = "Sato"
                };
                await userManager.CreateAsync(shopperUser, "ShopperPassword99*");
            }

            // 3. Seed default aisles & sample snacks if DB is completely empty (e.g. fresh Docker run)
            if (!await dbContext.Categories.AnyAsync())
            {
                var categories = new List<Category>
                {
                    new() { CategoryName = "Sweet & Savory Snacks", Color = "beni" },
                    new() { CategoryName = "Japanese Traditional Sweets", Color = "matcha" },
                    new() { CategoryName = "Chocolates & Candies", Color = "sakura" },
                    new() { CategoryName = "Cookies, Cakes & Biscuits", Color = "kinako" },
                    new() { CategoryName = "Chips & Crackers", Color = "shiso" }
                };
                await dbContext.Categories.AddRangeAsync(categories);
                await dbContext.SaveChangesAsync();

                var vegan = await dbContext.Diets.FirstOrDefaultAsync(d => d.Name == "Vegan");
                var vegetarian = await dbContext.Diets.FirstOrDefaultAsync(d => d.Name == "Vegetarian");
                var wheat = await dbContext.Allergens.FirstOrDefaultAsync(a => a.Name == "Wheat");
                var milk = await dbContext.Allergens.FirstOrDefaultAsync(a => a.Name == "Milk");
                var soy = await dbContext.Allergens.FirstOrDefaultAsync(a => a.Name == "Soy");

                var starterProducts = new List<Product>
                {
                    new()
                    {
                        ProductName = "Uji Matcha Castella Cake",
                        Description = "Soft, honey-scented sponge cake baked in Kyoto with stone-milled Uji green tea.",
                        Price = 12.50m,
                        UnitsInStock = 18,
                        Size = "1 Box (5 Slices)",
                        CategoryId = categories[1].CategoryID,
                        PrefectureId = 26, // Kyoto
                        Diets = vegetarian != null ? new List<Diet> { vegetarian } : new List<Diet>(),
                        Allergens = wheat != null && milk != null ? new List<Allergen> { wheat, milk } : new List<Allergen>()
                    },
                    new()
                    {
                        ProductName = "Hokkaido Butter & Sea Salt Senbei",
                        Description = "Crisp roasted rice crackers brushed with rich Hokkaido cream butter and Okhotsk sea salt.",
                        Price = 6.80m,
                        UnitsInStock = 3,
                        Size = "1 Bag (85g)",
                        CategoryId = categories[4].CategoryID,
                        PrefectureId = 1, // Hokkaido
                        Diets = vegetarian != null ? new List<Diet> { vegetarian } : new List<Diet>(),
                        Allergens = milk != null && soy != null ? new List<Allergen> { milk, soy } : new List<Allergen>()
                    },
                    new()
                    {
                        ProductName = "Fukuoka Amaou Strawberry Mochi",
                        Description = "Chewy glutinous rice cakes filled with sweet Fukuoka Amaou strawberry puree.",
                        Price = 9.20m,
                        UnitsInStock = 24,
                        Size = "1 Box (8 Pieces)",
                        CategoryId = categories[1].CategoryID,
                        PrefectureId = 40, // Fukuoka
                        Diets = vegan != null && vegetarian != null ? new List<Diet> { vegetarian, vegan } : new List<Diet>(),
                        Allergens = new List<Allergen>()
                    },
                    new()
                    {
                        ProductName = "Kochi Yuzu Peel Dark Chocolate",
                        Description = "Candied aromatic yuzu citrus peel from Kochi dipped in 70% dark chocolate.",
                        Price = 8.90m,
                        UnitsInStock = 0,
                        Size = "1 Pouch (60g)",
                        CategoryId = categories[2].CategoryID,
                        PrefectureId = 39, // Kochi
                        Diets = vegan != null && vegetarian != null ? new List<Diet> { vegetarian, vegan } : new List<Diet>(),
                        Allergens = soy != null ? new List<Allergen> { soy } : new List<Allergen>()
                    }
                };
                await dbContext.Products.AddRangeAsync(starterProducts);
                await dbContext.SaveChangesAsync();
            }

            // 4. Seed realistic sample orders & stock variation if no orders exist yet
            if (shopperUser != null && !await dbContext.Orders.AnyAsync() && await dbContext.Products.AnyAsync())
            {
                var sampleProducts = await dbContext.Products
                    .OrderBy(p => p.ProductID)
                    .Take(6)
                    .ToListAsync();

                if (sampleProducts.Count >= 3)
                {
                    // Set a couple of low-stock and out-of-stock items for realistic inventory alerts
                    sampleProducts[0].UnitsInStock = 4;
                    if (sampleProducts.Count > 4)
                        sampleProducts[4].UnitsInStock = 2;
                    if (sampleProducts.Count > 5)
                        sampleProducts[5].UnitsInStock = 0;

                    var demoOrders = new List<Order>
                    {
                        new()
                        {
                            UserId = shopperUser.Id,
                            OrderStatus = OrderStatus.Delivered,
                            TimeCreated = DateTime.UtcNow.AddDays(-6),
                            TimeConfirmed = DateTime.UtcNow.AddDays(-5),
                            OrderItems = new List<OrderItem>
                            {
                                new() { ProductID = sampleProducts[0].ProductID, Amount = 2, SinglePrice = sampleProducts[0].Price },
                                new() { ProductID = sampleProducts[1].ProductID, Amount = 1, SinglePrice = sampleProducts[1].Price }
                            }
                        },
                        new()
                        {
                            UserId = shopperUser.Id,
                            OrderStatus = OrderStatus.Shipping,
                            TimeCreated = DateTime.UtcNow.AddDays(-2),
                            TimeConfirmed = DateTime.UtcNow.AddDays(-1),
                            OrderItems = new List<OrderItem>
                            {
                                new() { ProductID = sampleProducts[2].ProductID, Amount = 3, SinglePrice = sampleProducts[2].Price },
                                new() { ProductID = sampleProducts[0].ProductID, Amount = 1, SinglePrice = sampleProducts[0].Price }
                            }
                        },
                        new()
                        {
                            UserId = shopperUser.Id,
                            OrderStatus = OrderStatus.Waiting,
                            TimeCreated = DateTime.UtcNow.AddHours(-4),
                            OrderItems = new List<OrderItem>
                            {
                                new() { ProductID = sampleProducts[1].ProductID, Amount = 2, SinglePrice = sampleProducts[1].Price }
                            }
                        }
                    };

                    await dbContext.Orders.AddRangeAsync(demoOrders);
                    await dbContext.SaveChangesAsync();
                }
            }
        }
    }
}
