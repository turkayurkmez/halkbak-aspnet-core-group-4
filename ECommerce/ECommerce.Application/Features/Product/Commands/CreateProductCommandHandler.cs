using System;
using ECommerce.Application.Contracts;
using ECommerce.Application.Requests;
using ECommerce.Application.Responses;

using Mapster;

namespace ECommerce.Application.Features.Product.Commands;

public class CreateProductCommandHandler(IUnitOfWork uow)
{

    public async Task<CreatedProductResponse> Handle(CreateProductRequest request)
    {
        var product = request.Adapt<ECommerce.Domain.Product>();
        await uow.Products.AddAsync(product);
        await uow.SaveChangesAsnc();

        return product.Adapt<CreatedProductResponse>();
    }

}
