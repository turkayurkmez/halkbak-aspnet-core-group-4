using ECommerce.Application.Contracts;
using ECommerce.Application.Requests;
using ECommerce.Domain;

namespace ECommerce.Application.Services;

public interface IProductService
{
    Task<Product> CreateAsync(CreateProductRequest request);
    Task<IReadOnlyList<Product>> GetAllAsync();
    Task<Product?> GetProductByIdAsync(int id);
    Task<IReadOnlyList<ProductSummary>> GetProductsWithProjection();

    Task<bool> IsExistsAsync(int id);  
    Task UpdateAsync(Product product);
}
