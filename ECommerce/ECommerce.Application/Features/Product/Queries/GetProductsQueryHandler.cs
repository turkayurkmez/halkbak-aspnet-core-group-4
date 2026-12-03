using System;
using ECommerce.Application.Contracts;
using ECommerce.Application.Requests;
using ECommerce.Application.Responses;
using Mapster;
using MediatR;

namespace ECommerce.Application.Features.Product.Queries;

public class GetProductsQueryHandler(IUnitOfWork uow) : IRequestHandler<GetProductsRequest, IReadOnlyList<ProductListResponse>>
{
    public async Task<IReadOnlyList<ProductListResponse>> Handle(GetProductsRequest request, CancellationToken cancellationToken)
    {
         var products = await uow.Products.ListAsync();
         var response = products.Adapt<IReadOnlyList<ProductListResponse>>();
         return response;
    }
}
