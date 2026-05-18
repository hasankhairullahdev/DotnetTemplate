using DotnetTemplate.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DotnetTemplate.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        // Check if data already exists
        if (await context.Categories.AnyAsync() || await context.Products.AnyAsync())
        {
            return; // Database has been seeded
        }

        // Seed Categories
        var categories = new List<Category>
        {
            new Category
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000001"),
                Code = "ELEC",
                Name = "Electronics",
                Description = "Electronic devices and accessories",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "System"
            },
            new Category
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000002"),
                Code = "CLOTH",
                Name = "Clothing",
                Description = "Fashion and apparel items",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "System"
            },
            new Category
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000003"),
                Code = "FOOD",
                Name = "Food",
                Description = "Food and beverage products",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "System"
            }
        };

        await context.Categories.AddRangeAsync(categories);
        await context.SaveChangesAsync();

        // Seed Products
        var products = new List<Product>
        {
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Laptop Dell XPS 15",
                Description = "High-performance laptop with Intel i7 processor, 16GB RAM, and 512GB SSD",
                Sku = "DELL-XPS15-001",
                Price = 1299.99m,
                Stock = 25,
                ImageUrl = "https://images.unsplash.com/photo-1593642632823-8f785ba67e45",
                IsActive = true,
                CategoryId = Guid.Parse("00000000-0000-0000-0000-000000000001"),
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "System"
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "iPhone 15 Pro",
                Description = "Latest iPhone with A17 Pro chip, 256GB storage, and titanium design",
                Sku = "APPLE-IP15P-256",
                Price = 999.99m,
                Stock = 50,
                ImageUrl = "https://images.unsplash.com/photo-1592286927505-4fd4d3d4ef9f",
                IsActive = true,
                CategoryId = Guid.Parse("00000000-0000-0000-0000-000000000001"),
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "System"
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Sony WH-1000XM5 Headphones",
                Description = "Premium noise-cancelling wireless headphones with 30-hour battery life",
                Sku = "SONY-WH1000XM5",
                Price = 399.99m,
                Stock = 40,
                ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e",
                IsActive = true,
                CategoryId = Guid.Parse("00000000-0000-0000-0000-000000000001"),
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "System"
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Samsung 4K Smart TV 55\"",
                Description = "Crystal UHD 4K TV with HDR and smart features",
                Sku = "SAMSUNG-TV55-4K",
                Price = 699.99m,
                Stock = 15,
                ImageUrl = "https://images.unsplash.com/photo-1593359677879-a4bb92f829d1",
                IsActive = true,
                CategoryId = Guid.Parse("00000000-0000-0000-0000-000000000001"),
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "System"
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Men's Casual T-Shirt",
                Description = "100% cotton comfortable t-shirt available in multiple colors",
                Sku = "CLOTH-TSHIRT-M",
                Price = 29.99m,
                Stock = 100,
                ImageUrl = "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab",
                IsActive = true,
                CategoryId = Guid.Parse("00000000-0000-0000-0000-000000000002"),
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "System"
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Women's Denim Jeans",
                Description = "Stylish slim-fit jeans with stretch fabric",
                Sku = "CLOTH-JEANS-W",
                Price = 79.99m,
                Stock = 75,
                ImageUrl = "https://images.unsplash.com/photo-1542272604-787c3835535d",
                IsActive = true,
                CategoryId = Guid.Parse("00000000-0000-0000-0000-000000000002"),
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "System"
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Winter Jacket",
                Description = "Warm and waterproof winter jacket with hood",
                Sku = "CLOTH-JACKET-W",
                Price = 149.99m,
                Stock = 30,
                ImageUrl = "https://images.unsplash.com/photo-1551028719-00167b16eac5",
                IsActive = true,
                CategoryId = Guid.Parse("00000000-0000-0000-0000-000000000002"),
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "System"
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Organic Coffee Beans",
                Description = "Premium arabica coffee beans, medium roast, 1kg pack",
                Sku = "FOOD-COFFEE-1KG",
                Price = 24.99m,
                Stock = 200,
                ImageUrl = "https://images.unsplash.com/photo-1559056199-641a0ac8b55e",
                IsActive = true,
                CategoryId = Guid.Parse("00000000-0000-0000-0000-000000000003"),
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "System"
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Dark Chocolate Bar",
                Description = "70% cocoa dark chocolate, 100g bar",
                Sku = "FOOD-CHOCO-100G",
                Price = 4.99m,
                Stock = 500,
                ImageUrl = "https://images.unsplash.com/photo-1511381939415-e44015466834",
                IsActive = true,
                CategoryId = Guid.Parse("00000000-0000-0000-0000-000000000003"),
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "System"
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Green Tea Pack",
                Description = "Premium Japanese green tea, 50 tea bags",
                Sku = "FOOD-TEA-50BAG",
                Price = 12.99m,
                Stock = 150,
                ImageUrl = "https://images.unsplash.com/photo-1564890369478-c89ca6d9cde9",
                IsActive = true,
                CategoryId = Guid.Parse("00000000-0000-0000-0000-000000000003"),
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "System"
            }
        };

        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();
    }
}

// Made with Bob