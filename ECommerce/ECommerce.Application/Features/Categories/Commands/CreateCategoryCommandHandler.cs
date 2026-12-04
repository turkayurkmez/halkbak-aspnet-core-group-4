using System;
using ECommerce.Application.Contracts;
using ECommerce.Application.Requests;
using ECommerce.Application.Responses;
using ECommerce.Domain;
using Mapster;
using MediatR;

namespace ECommerce.Application.Features.Categories.Commands;

public class CreateCategoryCommandHandler(IUnitOfWork uow) : IRequestHandler<CreateCategoryRequest, CategoryResponse>
{
    public async Task<CategoryResponse> Handle(CreateCategoryRequest request, CancellationToken cancellationToken)
    {
        var category = request.Adapt<Category>();
        await uow.Categories.AddAsync(category);
        await uow.SaveChangesAsnc();
        return category.Adapt<CategoryResponse>();
    }
}
