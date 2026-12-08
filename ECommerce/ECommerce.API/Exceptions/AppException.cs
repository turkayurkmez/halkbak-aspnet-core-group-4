using System;

namespace ECommerce.API.Exceptions;

public abstract class AppException(string message, int statusCode, Exception? innerException=null) : Exception(message,innerException)
{
    public int StatusCode { get; set; } = statusCode;
}

public class NotFoundException(string message): AppException(message, StatusCodes.Status404NotFound);
public class ForbiddenException(string message):AppException(message, StatusCodes.Status403Forbidden);

