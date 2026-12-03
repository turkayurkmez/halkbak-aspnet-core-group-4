using System;

namespace ECommerce.Application.Responses;

public record ProductListResponse(int Id, string Name, string Sku, decimal Price, int Stock, int CategoryId); 
