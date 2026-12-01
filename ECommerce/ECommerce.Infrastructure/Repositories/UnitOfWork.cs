using System;
using ECommerce.Application.Contracts;
using ECommerce.Domain;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

public class UnitOfWork(AppDbContext db) : IUnitOfWork
{
    private IProductRepository? _products;
    public IProductRepository Products => _products ?? new ProductRepository(db);

    private IRepository<Category>? _categories;
    public IRepository<Category> Categories => _categories ?? new Repository<Category>(db);

    private IRepository<Customer>? _customers;
    public IRepository<Customer> Customers => _customers ?? new Repository<Customer>(db);

    public void Dispose()
    {
        db.Dispose();
    }

    public async Task<int> SaveChangesAsnc()
    {

        try
        {
            return await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
           throw new InvalidOperationException("Veri güncellenirken hata oldu:",ex);
        }
    }
}
