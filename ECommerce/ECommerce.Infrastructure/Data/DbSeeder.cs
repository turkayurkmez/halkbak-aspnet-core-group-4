using System;
using ECommerce.Domain;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        await db.Database.MigrateAsync();

        if (!await db.Categories.AnyAsync())
        {
            var electronics = new Category{ Name =  "Elektronik"};
            var clothing = new Category{ Name =  "Giyim"};
            var books = new Category{ Name =  "Kitap"};

            db.Categories.AddRange(electronics,clothing,books);            
            await db.SaveChangesAsync();

            db.Products.AddRange(
                new Product{ Name = "JBL Kulaklık", CategoryId=electronics.Id, Price=1250, Sku="ELK-001", Stock=25},
                new Product{ Name = "Pamuklu Tişört", CategoryId=clothing.Id, Price=750, Sku="GYM-001", Stock=125},
                new Product{ Name = "Clean Architecture", CategoryId=books.Id, Price=1000, Sku="KTP-001", Stock=50}
            );
            await db.SaveChangesAsync();

        }
    }
}
