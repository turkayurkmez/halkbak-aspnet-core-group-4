using System;
using ECommerce.Domain;

namespace ECommerce.Application.Contracts;


public record ProductSummary(int Id, string Name, decimal Price); //Projeksiyon yapmak için tanımladık. DTO değildir!
public interface IProductRepository : IRepository<Product>
{
   Task<IReadOnlyList<Product>> GetByCategoryAsync(int categoryId);
   Task<IReadOnlyList<Product>> SearchByName(string name);
   Task<IReadOnlyList<ProductSummary>>   ListWithProjectionAsync();
}
