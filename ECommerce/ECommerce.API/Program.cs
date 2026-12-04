using System.Diagnostics;
using System.Text.Json.Serialization;
using ECommerce.API.Middlewares;
using ECommerce.API.Options;
using ECommerce.Application;
using ECommerce.Application.Contracts;
using ECommerce.Application.Extensions;
using ECommerce.Application.Features.Product.Commands;
using ECommerce.Application.Mapping;
using ECommerce.Application.Notifications;
using ECommerce.Application.Requests;
using ECommerce.Application.Services;
using ECommerce.Application.Validations;
using ECommerce.Infrastructure.Data;
using ECommerce.Infrastructure.Repositories;
using FluentValidation;
using Mapster;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
                .AddJsonOptions(option =>
                {
                    option.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                    option.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
                });

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer();
               
builder.Services.AddAuthorization();

//HttpContext nesnesinin oluştuğu yer burasıdır. Nesne içinde yer almasını istediğiniz servisler 
// ve middleware'ler builder üzerinde tanımlanmalıdır.
//Yani alet çantasını hazırladığınız yer burasıdır.
builder.Services.AddOpenApi();

builder.Services.Configure<ShopOptions>(builder.Configuration.GetSection(ShopOptions.SectionName));

//Application katmanında yer alan nesnelerin IoC kayıtları artık Application katmanında yapılıyor:
builder.Services.AddScoped<CreateProductCommandHandler>();
builder.Services.AddApplication();

var connectionString = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<AppDbContext>(options=>options.UseSqlite(connectionString));
//UnitOfWork sayesinde tüm repository'leri tek tek eklemek yerine, sadece UoW nesnesini ekleyeceksiniz:
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

var app = builder.Build();

//bu satırla birlikte çantanın fermuarını kapatmış oluyorsunuz.
//build dediğinizde tüm httpContext nesnesi içinde olması gereken servisler ve middleware'ler hazırlanır.

//Request Pipeline:
// app.Use(async(context, next) =>
// {
//    app.Logger.LogInformation("İstek geliyor....");      
//    await next(context);
//    app.Logger.LogInformation("Gelen istek: {Method} {Path} -> Dönen yanıt: {StatusCode}",context.Request.Method, context.Request.Path, context.Response.StatusCode); 
// });

// app.Use(async(context,next) =>
// {
//     var stopWatch = Stopwatch.StartNew();
//     await next();
//     stopWatch.Stop();
//     app.Logger.LogInformation("Yanıt için geçen süre: {Time} ms",stopWatch.ElapsedMilliseconds.ToString());
// });

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<RequestTimingMiddleware>();



var currency = app.Configuration["Shop:Currency"];
app.Logger.LogWarning("DİKKAT!!! Currencu değeri: {currency}",currency);

app.UseAuthentication(); //sen kimsin?
app.UseAuthorization(); //bunu yapmaya yetkin var mı?

app.MapGet("/ping", () => Results.Ok(new {durum="3. Aşama: Uygulama ayakta!"}));
app.MapGet("/hata", () => { throw new InvalidOperationException();});

app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();

    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    await DbSeeder.SeedAsync(db);
}

app.Run();

