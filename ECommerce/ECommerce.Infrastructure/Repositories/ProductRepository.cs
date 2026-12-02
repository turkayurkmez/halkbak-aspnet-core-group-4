using System;
using ECommerce.Application.Contracts;
using ECommerce.Domain;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace ECommerce.Infrastructure.Repositories;

public class ProductRepository(AppDbContext db) : Repository<Product>(db), IProductRepository
{
    public async Task<IReadOnlyList<Product>> GetByCategoryAsync(int categoryId)
    {
        return await db.Products.AsNoTracking().Include(p=>p.Category).Where(p => p.CategoryId == categoryId).ToListAsync();
    }
    public async Task<IReadOnlyList<ProductSummary>> ListWithProjectionAsync()
    {
        //Yukardaki ListAsync fonksiyonundan sadece bir farkı var: Select ile ürünün istediğim kısımlarını çekiyorum:
        var products = await db.Products.AsNoTracking()
                                .Select(p => new ProductSummary(Id: p.Id, Name: p.Name, Price: p.Price))
                                .ToListAsync();

        return products;
    }
    public async Task<IReadOnlyList<Product>> SearchByName(string name)
    {

        var result = (IReadOnlyList<Product>)await db.Products.AsNoTracking().Where(p => p.Name.Contains(name)).ToListAsync();
        return result;
    }


}


