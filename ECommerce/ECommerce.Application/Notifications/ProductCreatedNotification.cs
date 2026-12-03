using System;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ECommerce.Application.Notifications;

public record ProductCreatedNotification(int ProductId, string Name) : INotification;

public class ProductCreatedNotificationHandler(ILogger<ProductCreatedNotificationHandler> logger) : INotificationHandler<ProductCreatedNotification>
{
    public Task Handle(ProductCreatedNotification notification, CancellationToken cancellationToken)
    {
         logger.LogInformation("Ürün oluşturuldu: {ProductId}, {Name}",notification.ProductId,notification.Name);
         return Task.CompletedTask;
    }
}
