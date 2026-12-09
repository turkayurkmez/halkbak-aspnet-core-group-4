using System;

namespace ECommerce.Application.Services;

public class NotFoundException(string message) : Exception(message)
{
     

}
