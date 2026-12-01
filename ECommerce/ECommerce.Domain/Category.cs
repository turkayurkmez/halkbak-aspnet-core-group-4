using System;

namespace ECommerce.Domain;

public class Category : IEntity
{
  public int Id { get; set; }
  public string Name { get; set; } = string.Empty;

  public virtual List<Product> Products { get; set; } = [];


}
