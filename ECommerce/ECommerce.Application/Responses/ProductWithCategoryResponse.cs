using System;

namespace ECommerce.Application.Responses;


public record ProductWithCategoryResponse(string Name, string Sku, decimal Price, int Stock, string CategoryName);

