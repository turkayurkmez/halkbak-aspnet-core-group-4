using System;
using ECommerce.Application.Contracts;
using ECommerce.Application.Services;
using ECommerce.Domain;
using FluentAssertions;
using MapsterMapper;
using Moq;

namespace ECommerce.UnitTests;

public class ProductServiceTests
{

    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Mock<IProductRepository> _products = new();
    private readonly Mock<IMapper> _mapper = new();
    
    private ProductService CreateSut()
    {
        _uow.Setup(u=>u.Products).Returns(_products.Object);
        return new ProductService(_uow.Object);
    } 

    [Fact]
    public async Task GetById_yanlis_id_de_NotFoundException_Firlatir()
    {
        _products.Setup(p=>p.GetByIdAsync(42)).ReturnsAsync((Product?)null);
        var sut = CreateSut();

        var act = () => sut.GetProductByIdAsync(42);

        await act.Should().ThrowAsync<NotFoundException>().WithMessage("*42*");
    }

}
