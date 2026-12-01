using ECommerce.Application.Contracts;
using ECommerce.Application.Requests;
using ECommerce.Domain;

namespace ECommerce.Application.Services;

public class ProductService(IUnitOfWork uow) : IProductService
{
    // private readonly List<Product> inMemoryProducts = new()
    // {
    //     new Product{ Id=1, Name ="Ürün A", Price=100, CategoryId=1, Sku="Test-001", Stock=100},
    //     new Product{ Id=2, Name ="Ürün B", Price=100, CategoryId=1, Sku="Test-002", Stock=100},
    //     new Product{ Id=3, Name ="Ürün C", Price=100, CategoryId=1, Sku="Test-003", Stock=100},

    // };

   

    public async Task<IReadOnlyList<Product>> GetAllAsync()
    {
       
        return await uow.Products.ListAsync();
    }

    public async Task<Product?> GetProductByIdAsync(int id)
    {
       return await uow.Products.GetByIdAsync(id);
    }

    public async Task<Product> CreateAsync(CreateProductRequest request)
    {
        var product = new Product
        {
             CategoryId=request.CategoryId,
             Name = request.Name,
             Price = request.Price,
             Sku = request.Sku,
             Stock = request.Stock
        };
        await uow.Products.AddAsync(product);
        await uow.SaveChangesAsnc();
        return product;
    }

    public async Task<IReadOnlyList<ProductSummary>> GetProductsWithProjection()
    {
        return await uow.Products.ListWithProjectionAsync();
    }

    public async Task<bool> IsExistsAsync(int id)
    {
         return await uow.Products.IsExistsAsync(id);
    }

    public async Task UpdateAsync(Product product)
    {
        uow.Products.Update(product);
        await uow.SaveChangesAsnc();

    }
}
