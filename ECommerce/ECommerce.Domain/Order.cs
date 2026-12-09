using System;

namespace ECommerce.Domain;

public class Order : IEntity
{
   public int Id { get; set; }
   public int CustomerId { get; set; }
   public DateTime CreatedAt { get; set; }

   public virtual Customer? Customer { get; set; }

   // TODO 1: Bu siparişte hangi üründen kaç adet satın aldığını gösteren koleksiyon
   public List<OrderItem> Items { get; set; } = [];
 
   // TODO 2: O koleksiyon ile hesaplanacak Toplam Fiyat:
   public decimal CalculateTotal()
   {
       var subtotal = Items.Sum(i=>i.Quantity * i.UnitPrice);
       //testi geçmek için bulk değerler. 
       int atLeastQuantityForDiscount = 10;
       decimal discountRateMultiply = 0.95m;

       
       var totalQuantity = Items.Sum(i=>i.Quantity);

       return totalQuantity >= atLeastQuantityForDiscount ? subtotal * discountRateMultiply : subtotal;

   }

   
}
