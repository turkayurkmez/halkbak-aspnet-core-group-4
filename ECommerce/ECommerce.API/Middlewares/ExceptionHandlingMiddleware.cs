using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using ECommerce.API.Exceptions;
using Microsoft.IdentityModel.Tokens;

namespace ECommerce.API.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        //http isteği herhangi bir aşamada exception ile karşılaşırsa ne yapmak istiyoruz?
        try
        {
            await _next(context);
        }       
        catch (Exception ex)
        {
          

            if (context.Response.HasStarted)
            {
                  _logger.LogError(ex, "Bir Hata meydana geldi: {Method},{Path}", context.Request.Method, context.Request.Path);
                throw;
            }           
            await WriteProblemAsync(context,ex);
        }
        //Bir middlleware'in life-cycle'ı (nesne ömrü), singleton'dur. 
        //Yani constructor, sadece 1 kez çalışır. Bu durumda birden fazla çalışması gereken bir objeye bağımlılığı olduğunda (Mesela Db objesi) o zaman
        // bu bağımlılık Metot parametresi olarak girilmeli.





    }

    private async Task WriteProblemAsync(HttpContext context, Exception exception)
    {
        var instance = context.Request.Path.Value;
        //System.Diagnostics.Activity.Current.I
        IResult result;
        switch (exception)
        {
            case FluentValidation.ValidationException validation:
                var errors = validation.Errors.GroupBy(e => e.PropertyName)
                                              .ToDictionary(g => g.Key,
                                                            g => g.Select(e => e.ErrorMessage).ToArray());

                _logger.LogWarning("Doğrulama hatası: {Method} -> {Path} : 400 {ErrorCount} ", context.Request.Method, context.Request.Path, errors.Count);
                result = Results.ValidationProblem(errors, title: "Doğrulama Hatası", instance: instance);
                break;
            case AppException app:
                _logger.LogWarning("{Message}: {Method} -> {Path} : {StatusCode}", app.Message, context.Request.Method, context.Request.Path, app.StatusCode);
                result = Problem(app.StatusCode, title: Title(app.StatusCode), app.Message, instance);
                break;
            case UnauthorizedAccessException unauthorized:
                _logger.LogWarning("Kimlik doğrulama hatası: {Method} -> {Path} : 401", context.Request.Method, context.Request.Path);
                result = Problem(StatusCodes.Status401Unauthorized, Title(StatusCodes.Status401Unauthorized), unauthorized.Message, instance);
                break;
            default:
                _logger.LogError(exception, "Bilinmeyen bir hata meydana geldi: {Method},{Path}", context.Request.Method, context.Request.Path);
                result = Problem(StatusCodes.Status500InternalServerError, Title(StatusCodes.Status500InternalServerError), "Beklenmeyen bir hata oluştu", instance);
                break;
        }

        await result.ExecuteAsync(context);
    }



    private IResult Problem(int status, string title, string? detail, string? instance)
    {
        return Results.Problem(detail: detail, instance: instance, statusCode: status, title: title);
    }

    private string Title(int statusCode) => statusCode switch
    {
       StatusCodes.Status400BadRequest => "Genel istek kaynaklı hata",
       StatusCodes.Status401Unauthorized => "Kimlik doğrulanamadı",
       StatusCodes.Status403Forbidden => "Yetkisiz giriş",
       StatusCodes.Status404NotFound => "Kayıt bulunamadı",
       _ => "Beklenmeyen hata"

    };
   
}
