using System;
using ECommerce.Application.Contracts;
using ECommerce.Domain;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace ECommerce.Infrastructure.Repositories;

public class ProductRepository(AppDbContext db) : IProductRepository
{

    public async Task AddAsync(Product entity)
    {

        throw new NotImplementedException();
    }

    public async Task<IReadOnlyList<Product>> GetByCategoryAsync(int categoryId)
    {
       return await db.Products.AsNoTracking().Where(p=>p.CategoryId == categoryId).ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await db.Products.AsNoTracking().Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<bool> IsExistsAsync(int id)
    {
        return await db.Products.AnyAsync(p=>p.Id == id);
    }

    public async Task<IReadOnlyList<Product>> ListAsync()
    {
        return await db.Products.AsNoTracking().ToListAsync();
    }

    public async Task<IReadOnlyList<ProductSummary>> ListWithProjectionAsync()
    {
        //Yukardaki ListAsync fonksiyonundan sadece bir farkı var: Select ile ürünün istediğim kısımlarını çekiyorum:
        var products = await db.Products.AsNoTracking()
                                .Select(p => new ProductSummary(Id: p.Id, Name: p.Name, Price: p.Price))
                                .ToListAsync();

        return products;
    }

    public void Remove(Product entity)
    {
        throw new NotImplementedException();
    }

    public async Task<IReadOnlyList<Product>> SearchByName(string name)
    {

        var result = (IReadOnlyList<Product>) await db.Products.AsNoTracking().Where(p=>p.Name.Contains(name)).ToListAsync();

        return result;
    }

    public void Update(Product entity)
    {
        throw new NotImplementedException();
    }
}


