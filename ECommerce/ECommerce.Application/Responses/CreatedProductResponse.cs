using System;
using System.Data;

namespace ECommerce.Application.Responses;

public record CreatedProductResponse(int Id, string Name, string Sku, decimal Price, int Stock, int CategoryId);

