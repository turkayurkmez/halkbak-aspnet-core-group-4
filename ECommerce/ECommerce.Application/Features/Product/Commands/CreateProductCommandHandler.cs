using System;
using ECommerce.Application.Contracts;
using ECommerce.Application.Requests;
using ECommerce.Application.Responses;

using Mapster;
using MediatR;

namespace ECommerce.Application.Features.Product.Commands;

public class CreateProductCommandHandler(IUnitOfWork uow) : IRequestHandler<CreateProductRequest, CreatedProductResponse>
{

    // public async Task<CreatedProductResponse> Handle(CreateProductRequest request)
    // {
    //     var product = request.Adapt<ECommerce.Domain.Product>();
    //     await uow.Products.AddAsync(product);
    //     await uow.SaveChangesAsnc();

    //     return product.Adapt<CreatedProductResponse>();
    // }

    public async Task<CreatedProductResponse> Handle(CreateProductRequest request, CancellationToken cancellationToken)
    {
        var product = request.Adapt<Domain.Product>();
        await uow.Products.AddAsync(product);
        await uow.SaveChangesAsnc();

        return product.Adapt<CreatedProductResponse>();
    }
}
