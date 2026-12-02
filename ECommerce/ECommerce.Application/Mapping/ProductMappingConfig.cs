using System;
using ECommerce.Application.Requests;
using ECommerce.Application.Responses;
using ECommerce.Domain;
using Mapster;

namespace ECommerce.Application.Mapping;

public class ProductMappingConfig : IRegister
{

    /*
       Bu konfigürasyonu basit mapping için yapmak zorunda değilsiniz. Ancak karmaşık mapping'lerde veya kendi kurallarınız
       ile çalışması gereken dönüştürme işlemlerinde (örneğin kaynaktaki isim hedef ile uyuşmuyorsa....) bu konfigürasyonu
       yapmalısınız.
    */ 
    public void Register(TypeAdapterConfig config)
    {
         config.NewConfig<Product,ProductWithCategoryResponse>()
               .Map(dest=>dest.CategoryName, src=>src.Category != null ? src.Category.Name: string.Empty);

         config.NewConfig<CreateProductRequest, Product>()
               .Ignore(dest=>dest.Id, dest=>dest.Category!);      

         //Örnek:
        //  config.NewConfig<Order, OrderDto>()
        //        .Map(dest=>dest.Total, src=>src.CalculateTotal());      
    }
}
