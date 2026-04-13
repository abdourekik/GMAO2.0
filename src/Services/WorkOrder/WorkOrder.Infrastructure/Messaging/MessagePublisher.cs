using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

namespace WorkOrder.Infrastructure.Messaging;

public interface IMessagePublisher
{
    void PublishWorkOrderCreated(object eventData);
    void PublishWorkOrderAssigned(object eventData);
    void PublishWorkOrderCompleted(object eventData);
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

    public void PublishWorkOrderCreated(object eventData)
    {
        PublishEvent("workorder.created", eventData);
    }

    public void PublishWorkOrderAssigned(object eventData)
    {
        PublishEvent("workorder.assigned", eventData);
    }

    public void PublishWorkOrderCompleted(object eventData)
    {
        PublishEvent("workorder.completed", eventData);
    }

    private void PublishEvent(string routingKey, object eventData)
    {
        var message = JsonSerializer.Serialize(eventData);
        var body = Encoding.UTF8.GetBytes(message);

        _channel.BasicPublish(
            exchange: ExchangeName,
            routingKey: routingKey,
            basicProperties: null,
            body: body
        );

        _logger.LogInformation("Published RabbitMQ event {RoutingKey}", routingKey);
    }

    public void Dispose()
    {
        _channel?.Close();
        _connection?.Close();
    }
}