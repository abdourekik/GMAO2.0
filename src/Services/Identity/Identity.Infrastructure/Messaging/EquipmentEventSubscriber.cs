using System.Text;
using System.Text.Json;
using Identity.Domain.Events;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Identity.Infrastructure.Messaging;

public class EquipmentEventSubscriber : IDisposable
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly ILogger _logger;
    private const string ExchangeName = "gmao_events";
    private const string QueueName = "identity_equipment_events";

    public EquipmentEventSubscriber(ILogger logger, IConfiguration configuration)
    {
        _logger = logger;

        var factory = new ConnectionFactory
        {
            HostName = configuration["RabbitMQ:HostName"] ?? "localhost",
            Port = int.Parse(configuration["RabbitMQ:Port"] ?? "5672"),
            UserName = configuration["RabbitMQ:UserName"] ?? "guest",
            Password = configuration["RabbitMQ:Password"] ?? "guest"
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();

        // Declare exchange (must match publisher)
        _channel.ExchangeDeclare(
            exchange: ExchangeName,
            type: ExchangeType.Topic,
            durable: true,
            autoDelete: false
        );

        // Declare queue
        _channel.QueueDeclare(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null
        );

        // Bind queue to exchange with routing key
        _channel.QueueBind(
            queue: QueueName,
            exchange: ExchangeName,
            routingKey: "equipment.created"
        );

        _logger.LogInformation("RabbitMQ Subscriber waiting for equipment.created events on queue {QueueName}", QueueName);
    }

    public void StartListening()
    {
        var consumer = new EventingBasicConsumer(_channel);

        consumer.Received += (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);

            try
            {
                var equipmentEvent = JsonSerializer.Deserialize<EquipmentCreatedEvent>(message);

                _logger.LogInformation(
                    "Received equipment.created event for equipment {EquipmentId} '{EquipmentName}' from tenant {TenantId}",
                    equipmentEvent?.EquipmentId,
                    equipmentEvent?.Name,
                    equipmentEvent?.TenantId
                );

                // Acknowledge message
                _channel.BasicAck(deliveryTag: ea.DeliveryTag, multiple: false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing equipment.created event");
                // Reject and requeue if processing fails
                _channel.BasicNack(deliveryTag: ea.DeliveryTag, multiple: false, requeue: true);
            }
        };

        _channel.BasicConsume(
            queue: QueueName,
            autoAck: false,
            consumer: consumer
        );
    }

    public void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
    }
}