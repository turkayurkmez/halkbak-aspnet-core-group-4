using System;

namespace ECommerce.Domain;

public interface IEntity
{
  //Bu bir marker interface. Tek görevi, sınıfları işaretlemek.
   int Id {get;set;}
}
