using System;
using ECommerce.Application.Responses;
using MediatR;

namespace ECommerce.Application.Requests;

public record GetProductsRequest : IRequest<IReadOnlyList<ProductListResponse>>;


