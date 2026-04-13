namespace Integration.Infrastructure.Services;

public interface IWebhookDeliveryService
{
    Task DeliverWebhookAsync(Guid webhookId, string eventType, string routingKey, string payload);
    Task RetryFailedDeliveriesAsync();
}
