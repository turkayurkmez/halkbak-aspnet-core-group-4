using System.Text;
using System.Text.Json.Serialization;
using ECommerce.API.Authorization;
using ECommerce.API.Middlewares;
using ECommerce.API.OpenApi;
using ECommerce.API.Options;
using ECommerce.Application.Auth;
using ECommerce.Application.Contracts;
using ECommerce.Application.Extensions;
using ECommerce.Application.Features.Product.Commands;
using ECommerce.Infrastructure.Data;
using ECommerce.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Serilog;


Log.Logger = new LoggerConfiguration().WriteTo.Console()
                                              .CreateBootstrapLogger();

var builder = WebApplication.CreateBuilder(args);

//Bu uygulama artık log aracı olarak Serilog kullanır. Serilog'un nasıl kullanılacağı (nereye yazılacak, formatı ne olacak) gibi bilgileri appsettings
//dosyasından okur:
builder.Host.UseSerilog((context, services, config) =>
{
    config.ReadFrom.Configuration(context.Configuration)
          .ReadFrom.Services(services)
          .Enrich.FromLogContext();
});


builder.Services.AddControllers()
                .AddJsonOptions(option =>
                {
                    option.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                    option.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
                });

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(
                    bearer =>
                    {
                        bearer.MapInboundClaims = false;
                        bearer.TokenValidationParameters = new TokenValidationParameters
                        {
                            ValidateIssuer = true,
                            ValidIssuer = JwtService.Issuer,
                            ValidateAudience = true,
                            ValidAudience = JwtService.Audience,
                            ValidateIssuerSigningKey = true,
                            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtService.SigninKey)),
                            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                            ValidateLifetime = true,
                            RoleClaimType = "role",

                        };


                    }
                );

builder.Services.AddAuthorization(option =>
{
    option.AddPolicy("EmailRequired", configure => configure.RequireAuthenticatedUser()
                                                   .RequireClaim(JwtRegisteredClaimNames.Email));

    option.AddPolicy("MinimumAge16", policy => policy.RequireAuthenticatedUser()
                                                    .AddRequirements(new MinimumAgeRequirement(16)));
});

//MinimumAgeRequirement'ı değerlendiren handler. Kaydedilmezse politika hiçbir zaman karşılanmaz.
builder.Services.AddSingleton<IAuthorizationHandler, MinimumAgeHandler>();

//HttpContext nesnesinin oluştuğu yer burasıdır. Nesne içinde yer almasını istediğiniz servisler 
// ve middleware'ler builder üzerinde tanımlanmalıdır.
//Yani alet çantasını hazırladığınız yer burasıdır.
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<BearerSecuritySchemeTranformer>();
    options.AddOperationTransformer<AuthorizeOperationTransformer>();
});

builder.Services.Configure<ShopOptions>(builder.Configuration.GetSection(ShopOptions.SectionName));

//Application katmanında yer alan nesnelerin IoC kayıtları artık Application katmanında yapılıyor:
builder.Services.AddScoped<CreateProductCommandHandler>();
builder.Services.AddApplication();

var connectionString = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));
//UnitOfWork sayesinde tüm repository'leri tek tek eklemek yerine, sadece UoW nesnesini ekleyeceksiniz:
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

//builder.Services.AddProblemDetails();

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
//app.UseExceptionHandler();
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<RequestTimingMiddleware>();



var currency = app.Configuration["Shop:Currency"];
app.Logger.LogWarning("DİKKAT!!! Currencu değeri: {currency}", currency);

app.UseAuthentication(); //sen kimsin?
app.UseAuthorization(); //bunu yapmaya yetkin var mı?

app.MapGet("/ping", () => Results.Ok(new { durum = "3. Aşama: Uygulama ayakta!" }));
app.MapGet("/hata", () => { throw new InvalidOperationException(); });

app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("ECommerce API")
               .AddPreferredSecuritySchemes("Bearer");

    });



    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    await DbSeeder.SeedAsync(db);
}

app.Run();

