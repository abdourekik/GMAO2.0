using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Notification.API.Models;
using Notification.API.Services;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Notification.API.BackgroundServices;

public class NotificationListenerService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<NotificationListenerService> _logger;
    private readonly IConfiguration _configuration;
    private IConnection? _connection;
    private IModel? _channel;
    private const string ExchangeName = "gmao_events";

    public NotificationListenerService(IServiceProvider serviceProvider, ILogger<NotificationListenerService> logger, IConfiguration configuration)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
        _configuration = configuration;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        stoppingToken.Register(() => _logger.LogInformation("Notification background service stopping"));

        Task.Run(() =>
        {
            try
            {
                var factory = new ConnectionFactory
                {
                    HostName = _configuration["RabbitMQ:HostName"] ?? "localhost",
                    Port = int.Parse(_configuration["RabbitMQ:Port"] ?? "5672"),
                    UserName = _configuration["RabbitMQ:UserName"] ?? "guest",
                    Password = _configuration["RabbitMQ:Password"] ?? "guest"
                };

                _connection = factory.CreateConnection();
                _channel = _connection.CreateModel();

                // Declare exchange
                _channel.ExchangeDeclare(
                    exchange: ExchangeName,
                    type: ExchangeType.Topic,
                    durable: true,
                    autoDelete: false
                );

                // Declare queue for ALL gmao events
                var queueName = "notification_service_queue";
                _channel.QueueDeclare(
                    queue: queueName,
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    arguments: null
                );

                // Subscribe to ALL events using wildcard #
                _channel.QueueBind(queue: queueName, exchange: ExchangeName, routingKey: "equipment.#");
                _channel.QueueBind(queue: queueName, exchange: ExchangeName, routingKey: "workorder.#");
                _channel.QueueBind(queue: queueName, exchange: ExchangeName, routingKey: "inventory.#");
                _channel.QueueBind(queue: queueName, exchange: ExchangeName, routingKey: "sparepart.#");

                _logger.LogInformation("Notification service listening for GMAO events on queue {QueueName}", queueName);
                _logger.LogInformation("Subscribed to routing keys: equipment.#, workorder.#, inventory.#, sparepart.#");

                var consumer = new EventingBasicConsumer(_channel);

                consumer.Received += async (model, ea) =>
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);
                    var routingKey = ea.RoutingKey;

                    _logger.LogInformation("Event received with routing key {RoutingKey}", routingKey);

                    try
                    {
                        var notification = CreateNotification(routingKey, message);

                        // Save to MongoDB
                        using var scope = _serviceProvider.CreateScope();
                        var repo = scope.ServiceProvider.GetRequiredService<NotificationRepository>();
                        await repo.SaveAsync(notification);

                        _logger.LogInformation("Notification saved to MongoDB: {NotificationTitle}", notification.Title);
                        _logger.LogInformation("Email notification queued: {EmailMessage}", notification.Message);

                        _channel.BasicAck(deliveryTag: ea.DeliveryTag, multiple: false);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error processing notification for routing key {RoutingKey}", routingKey);
                        _channel.BasicNack(deliveryTag: ea.DeliveryTag, multiple: false, requeue: true);
                    }
                };

                _channel.BasicConsume(queue: queueName, autoAck: false, consumer: consumer);

                // Keep alive
                while (!stoppingToken.IsCancellationRequested)
                {
                    Task.Delay(1000, stoppingToken).Wait(stoppingToken);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to start Notification Listener service");
            }
        }, stoppingToken);

        return Task.CompletedTask;
    }

    private NotificationMessage CreateNotification(string routingKey, string rawPayload)
    {
        var doc = JsonDocument.Parse(rawPayload);
        var root = doc.RootElement;

        return routingKey switch
        {
            "equipment.created" => new NotificationMessage
            {
                EventType = "equipment.created",
                Title = "🔧 New Equipment Added",
                Message = $"Equipment '{GetString(root, "Name")}' (SN: {GetString(root, "SerialNumber")}) has been added to the system.",
                EntityId = GetString(root, "EquipmentId"),
                EntityName = GetString(root, "Name"),
                TenantId = Guid.Parse(GetString(root, "TenantId")),
                ReceivedAt = DateTime.UtcNow,
                IsRead = false,
                RawPayload = rawPayload
            },
            "workorder.created" => new NotificationMessage
            {
                EventType = "workorder.created",
                Title = "📋 New Work Order Created",
                Message = $"Work order '{GetString(root, "Title")}' has been created for equipment '{GetString(root, "EquipmentName")}' with {GetString(root, "Priority")} priority.",
                EntityId = GetString(root, "WorkOrderId"),
                EntityName = GetString(root, "Title"),
                TenantId = Guid.Parse(GetString(root, "TenantId")),
                ReceivedAt = DateTime.UtcNow,
                IsRead = false,
                RawPayload = rawPayload
            },
            "workorder.assigned" => new NotificationMessage
            {
                EventType = "workorder.assigned",
                Title = "👤 Work Order Assigned",
                Message = $"Work order '{GetString(root, "Title")}' has been assigned to {GetString(root, "AssignedToUserName")}.",
                EntityId = GetString(root, "WorkOrderId"),
                EntityName = GetString(root, "Title"),
                TenantId = Guid.Parse(GetString(root, "TenantId")),
                ReceivedAt = DateTime.UtcNow,
                IsRead = false,
                RawPayload = rawPayload
            },
            "workorder.completed" => new NotificationMessage
            {
                EventType = "workorder.completed",
                Title = "✅ Work Order Completed",
                Message = $"Work order '{GetString(root, "Title")}' has been completed successfully.",
                EntityId = GetString(root, "WorkOrderId"),
                EntityName = GetString(root, "Title"),
                TenantId = Guid.Parse(GetString(root, "TenantId")),
                ReceivedAt = DateTime.UtcNow,
                IsRead = false,
                RawPayload = rawPayload
            },
            "sparepart.created" => new NotificationMessage
            {
                EventType = "sparepart.created",
                Title = "📦 New Spare Part Added",
                Message = $"Spare part '{GetString(root, "Name")}' (PN: {GetString(root, "PartNumber")}) has been added to inventory.",
                EntityId = GetString(root, "SparePartId"),
                EntityName = GetString(root, "Name"),
                TenantId = Guid.Parse(GetString(root, "TenantId")),
                ReceivedAt = DateTime.UtcNow,
                IsRead = false,
                RawPayload = rawPayload
            },
            "inventory.lowstock" => new NotificationMessage
            {
                EventType = "inventory.lowstock",
                Title = "⚠️ Low Stock Alert",
                Message = $"Spare part '{GetString(root, "Name")}' is running low. Current stock: {GetString(root, "CurrentStock")}, Minimum: {GetString(root, "MinimumLevel")}",
                EntityId = GetString(root, "SparePartId"),
                EntityName = GetString(root, "Name"),
                TenantId = Guid.Parse(GetString(root, "TenantId")),
                ReceivedAt = DateTime.UtcNow,
                IsRead = false,
                RawPayload = rawPayload
            },
            "supplier.created" => new NotificationMessage
            {
                EventType = "supplier.created",
                Title = "🏢 New Supplier Added",
                Message = $"Supplier '{GetString(root, "CompanyName")}' has been added to the system.",
                EntityId = GetString(root, "SupplierId"),
                EntityName = GetString(root, "CompanyName"),
                TenantId = Guid.Parse(GetString(root, "TenantId")),
                ReceivedAt = DateTime.UtcNow,
                IsRead = false,
                RawPayload = rawPayload
            },
            _ => new NotificationMessage
            {
                EventType = routingKey,
                Title = $"📢 System Event: {routingKey}",
                Message = $"Event received: {routingKey}",
                TenantId = Guid.Empty,
                ReceivedAt = DateTime.UtcNow,
                IsRead = false,
                RawPayload = rawPayload
            }
        };
    }

    private string GetString(JsonElement root, string propertyName)
    {
        try
        {
            return root.GetProperty(propertyName).ToString();
        }
        catch
        {
            return "Unknown";
        }
    }

    public override void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
        base.Dispose();
    }
}