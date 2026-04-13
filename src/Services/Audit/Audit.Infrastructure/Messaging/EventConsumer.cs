using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Audit.Domain.Entities;
using Audit.Domain.Enums;
using Audit.Infrastructure.Data;

namespace Audit.Infrastructure.Messaging;

/// <summary>
/// Consumes events from RabbitMQ and creates audit logs automatically
/// </summary>
public class EventConsumer : BackgroundService
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly ILogger<EventConsumer> _logger;
    private readonly AuditDbContext _auditContext;
    private const string ExchangeName = "gmao_events";

    public EventConsumer(
        IConfiguration configuration,
        ILogger<EventConsumer> logger,
        AuditDbContext auditContext)
    {
        _logger = logger;
        _auditContext = auditContext;

        var factory = new ConnectionFactory
        {
            HostName = configuration["RabbitMQ:HostName"] ?? "localhost",
            Port = int.Parse(configuration["RabbitMQ:Port"] ?? "5672"),
            UserName = configuration["RabbitMQ:UserName"] ?? "guest",
            Password = configuration["RabbitMQ:Password"] ?? "guest"
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();

        _channel.ExchangeDeclare(
            exchange: ExchangeName,
            type: ExchangeType.Topic,
            durable: true,
            autoDelete: false
        );

        // Create queue for audit service
        var queueName = "audit_service_queue";
        _channel.QueueDeclare(
            queue: queueName,
            durable: true,
            exclusive: false,
            autoDelete: false
        );

        // Subscribe to ALL events for auditing
        _channel.QueueBind(queueName, ExchangeName, "#");

        _logger.LogInformation("[Audit] Connected to RabbitMQ and subscribed to all events");
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var consumer = new EventingBasicConsumer(_channel);
        
        consumer.Received += async (model, ea) =>
        {
            try
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                var routingKey = ea.RoutingKey;

                _logger.LogInformation("[Audit] Received event: {RoutingKey}", routingKey);

                // Create audit log from event
                await CreateAuditLogFromEvent(routingKey, message);

                _channel.BasicAck(ea.DeliveryTag, false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[Audit] Error processing event");
                _channel.BasicNack(ea.DeliveryTag, false, true);
            }
        };

        _channel.BasicConsume(
            queue: "audit_service_queue",
            autoAck: false,
            consumer: consumer
        );

        return Task.CompletedTask;
    }

    private async Task CreateAuditLogFromEvent(string routingKey, string messageJson)
    {
        // Parse routing key (e.g., "equipment.created", "workorder.updated")
        var parts = routingKey.Split('.');
        if (parts.Length < 2) return;

        var entityType = parts[0];
        var action = parts[1];

        var auditLog = new AuditLog
        {
            ServiceName = entityType,
            Action = MapActionFromString(action),
            EntityType = MapEntityTypeFromString(entityType),
            Timestamp = DateTime.UtcNow,
            Metadata = new Dictionary<string, string>
            {
                { "RoutingKey", routingKey },
                { "EventData", messageJson }
            }
        };

        // Try to extract common fields from event data
        try
        {
            using var doc = JsonDocument.Parse(messageJson);
            var root = doc.RootElement;

            if (root.TryGetProperty("TenantId", out var tenantId))
                auditLog.TenantId = tenantId.GetGuid();

            if (root.TryGetProperty("UserId", out var userId))
                auditLog.UserId = userId.GetGuid();

            if (root.TryGetProperty("UserEmail", out var email))
                auditLog.UserEmail = email.GetString();
        }
        catch
        {
            // If parsing fails, continue with basic audit log
        }

        await _auditContext.AuditLogs.InsertOneAsync(auditLog);
        _logger.LogInformation("[Audit] Created audit log for {RoutingKey}", routingKey);
    }

    private ActionType MapActionFromString(string action)
    {
        return action.ToLower() switch
        {
            "created" => ActionType.Create,
            "updated" => ActionType.Update,
            "deleted" => ActionType.Delete,
            "completed" => ActionType.Complete,
            "cancelled" => ActionType.Cancel,
            "assigned" => ActionType.Assign,
            _ => ActionType.Read
        };
    }

    private EntityType MapEntityTypeFromString(string entity)
    {
        return entity.ToLower() switch
        {
            "equipment" => EntityType.Equipment,
            "workorder" => EntityType.WorkOrder,
            "inventory" => EntityType.Inventory,
            "document" => EntityType.Document,
            "schedule" => EntityType.Schedule,
            "tenant" => EntityType.Tenant,
            "user" => EntityType.User,
            _ => EntityType.Settings
        };
    }

    public override void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
        base.Dispose();
    }
}
