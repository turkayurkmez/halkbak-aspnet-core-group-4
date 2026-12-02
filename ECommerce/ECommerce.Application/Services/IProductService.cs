using ECommerce.Application.Contracts;
using ECommerce.Application.Requests;
using ECommerce.Application.Responses;
using ECommerce.Domain;

namespace ECommerce.Application.Services;

public interface IProductService
{
    Task<Product> CreateAsync(CreateProductRequest request);
    Task<IReadOnlyList<Product>> GetAllAsync();
    Task<Product?> GetProductByIdAsync(int id);
    Task<IReadOnlyList<ProductSummary>> GetProductsWithProjection();

    Task<IReadOnlyList<ProductWithCategoryResponse>> GetProductsByCategory(int id);

    Task<bool> IsExistsAsync(int id);  
    Task UpdateAsync(Product product);
}
