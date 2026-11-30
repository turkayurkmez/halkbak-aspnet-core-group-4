using ECommerce.Application.Contracts;
using ECommerce.Domain;

namespace ECommerce.Application.Services;

public class ProductService(IProductRepository productRepository) : IProductService
{
    // private readonly List<Product> inMemoryProducts = new()
    // {
    //     new Product{ Id=1, Name ="Ürün A", Price=100, CategoryId=1, Sku="Test-001", Stock=100},
    //     new Product{ Id=2, Name ="Ürün B", Price=100, CategoryId=1, Sku="Test-002", Stock=100},
    //     new Product{ Id=3, Name ="Ürün C", Price=100, CategoryId=1, Sku="Test-003", Stock=100},

    // };

   

    public async Task<IReadOnlyList<Product>> GetAllAsync()
    {
       
        return await productRepository.ListAsync();
    }

    public async Task<Product?> GetProductByIdAsync(int id)
    {
       return await  productRepository.GetByIdAsync(id);
    }

    public async Task<Product> CreateAsync(Product product)
    {
        await productRepository.AddAsync(product);
        return product;
    }

    public async Task<IReadOnlyList<ProductSummary>> GetProductsWithProjection()
    {
        return await productRepository.ListWithProjectionAsync();
    }
}
