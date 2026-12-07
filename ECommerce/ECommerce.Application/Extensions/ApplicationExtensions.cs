using System;
using ECommerce.Application.Auth;
using ECommerce.Application.Behaviors;
using ECommerce.Application.Features.Product.Commands;
using ECommerce.Application.Mapping;
using ECommerce.Application.Notifications;
using ECommerce.Application.Services;
using ECommerce.Application.Validations;
using FluentValidation;
using Mapster;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerce.Application.Extensions;

public static class ApplicationExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddSingleton<INotificationChannel, EmailChannel>();
        services.AddSingleton<INotificationChannel, SMSChannel>();
        services.AddSingleton<INotificationChannel, WhatsAppChannel>();
        services.AddScoped<NotificationService>();

        //Belirtilen sınıfın içine git ve IValitator veya AbstractValidator sınıflarından türeyen tüm validatörleri ekle:
        services.AddValidatorsFromAssemblyContaining<CreateProductRequestValidator>();
        //eğer özel bir mapping konfügrasyonunuz varsa aşağıdaki ayarlarla konfigürasyonu kaydedin:
        //Özel bir şey yoksa çok da gerekli değil. 
        // TypeAdapterConfig.GlobalSettings.Default.RequireDestinationMemberSource(true);
        // TypeAdapterConfig.GlobalSettings.Scan(typeof(ProductMappingConfig).Assembly);
        // services.AddMapster();
        // TypeAdapterConfig.GlobalSettings.Compile();


        services.AddMediatR(option=>{
            option.RegisterServicesFromAssemblyContaining<CreateProductCommandHandler>();
            option.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        services.AddSingleton<InMemoryUsers>();
        services.AddScoped<IJWTService,JwtService>();

        return services;
    }
}
