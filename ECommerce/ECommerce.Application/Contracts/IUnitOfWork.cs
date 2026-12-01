using System;
using ECommerce.Domain;

namespace ECommerce.Application.Contracts;

public interface IUnitOfWork : IDisposable
{
    IProductRepository Products {get;}
    IRepository<Category> Categories {get;}

    IRepository<Customer> Customers {get;}

    Task<int> SaveChangesAsnc();
}
