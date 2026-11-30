using System;
using ECommerce.Application.Contracts;
using ECommerce.Domain;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

public class ProductRepository(AppDbContext db) : IProductRepository
{

    public Task AddAsync(Product entity)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<Product>> GetByCategoryAsync(int categoryId)
    {
        throw new NotImplementedException();
    }

    public Task<Product?> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<bool> IsExistsAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<IReadOnlyList<Product>> ListAsync()
    {
        return await db.Products.ToListAsync();
    }

    public void Remove(Product entity)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<Product>> SearchByName(string name)
    {
        throw new NotImplementedException();
    }

    public void Update(Product entity)
    {
        throw new NotImplementedException();
    }
}
