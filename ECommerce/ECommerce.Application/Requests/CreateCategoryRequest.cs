using System;
using ECommerce.Application.Responses;
using MediatR;

namespace ECommerce.Application.Requests;

public record CreateCategoryRequest(string Name) : IRequest<CategoryResponse>;
