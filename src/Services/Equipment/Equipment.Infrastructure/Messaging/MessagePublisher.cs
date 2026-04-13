using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

namespace Equipment.Infrastructure.Messaging;

public interface IMessagePublisher
{
    void PublishEquipmentCreated(object eventData);
}

public class MessagePublisher : IMessagePublisher, IDisposable
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly ILogger<MessagePublisher> _logger;
    private const string ExchangeName = "gmao_events";

    public MessagePublisher(ILogger<MessagePublisher> logger, IConfiguration configuration)
    {
        _logger = logger;

        try
        {
            var factory = new ConnectionFactory
            {
                HostName = configuration["RabbitMQ:HostName"] ?? "localhost",
                Port = int.Parse(configuration["RabbitMQ:Port"] ?? "5672"),
                UserName = configuration["RabbitMQ:UserName"] ?? "guest",
                Password = configuration["RabbitMQ:Password"] ?? "guest"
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

            _logger.LogInformation("RabbitMQ MessagePublisher initialized for exchange {Exchange}", ExchangeName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to initialize RabbitMQ MessagePublisher");
            throw;
        }
    }

    public void PublishEquipmentCreated(object eventData)
    {
        var message = JsonSerializer.Serialize(eventData);
        var body = Encoding.UTF8.GetBytes(message);

        _channel.BasicPublish(
            exchange: ExchangeName,
            routingKey: "equipment.created",
            basicProperties: null,
            body: body
        );

        string equipmentId = "unknown";
        try
        {
            var equipmentData = eventData as dynamic;
            equipmentId = equipmentData?.EquipmentId?.ToString() ?? "unknown";
        }
        catch { }
        _logger.LogInformation("Published RabbitMQ event {RoutingKey} for equipment {EquipmentId}",
            "equipment.created", (object)equipmentId);
    }

    public void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
    }
}