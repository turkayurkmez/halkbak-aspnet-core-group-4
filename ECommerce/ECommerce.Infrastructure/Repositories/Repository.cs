using System;
using ECommerce.Application.Contracts;
using ECommerce.Domain;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Repositories;

public class Repository<T>(AppDbContext db) : IRepository<T> where T : class, IEntity,new()
{
        //İster ürün olsun, ister sipariş, isterse müşteri... Buradaki fonksiyonların hepsi ortak.

    protected AppDbContext Db {get;}  = db;
    protected DbSet<T> Set => Db.Set<T>();
    public async Task AddAsync(T entity) => await Set.AddAsync(entity);   

    public async Task<T?> GetByIdAsync(int id) => await Set.FindAsync(id);   

    public async Task<bool> IsExistsAsync(int id) => await Set.AnyAsync(x=>x.Id == id);   

    public async Task<IReadOnlyList<T>> ListAsync() => await Set.AsNoTracking().ToListAsync();

    public void Remove(T entity) => Set.Remove(entity);    

    public void Update(T entity) => Set.Update(entity);
    
}
