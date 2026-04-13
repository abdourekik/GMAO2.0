using Identity.Infrastructure.Messaging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Identity.API.BackgroundServices;

public class RabbitMQListenerService : BackgroundService
{
    private readonly ILogger<RabbitMQListenerService> _logger;
    private readonly IConfiguration _configuration;
    private EquipmentEventSubscriber? _subscriber;

    public RabbitMQListenerService(ILogger<RabbitMQListenerService> logger, IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        stoppingToken.Register(() => _logger.LogInformation("RabbitMQ Listener background service is stopping"));

        Task.Run(() =>
        {
            try
            {
                _subscriber = new EquipmentEventSubscriber(_logger, _configuration);
                _subscriber.StartListening();
                _logger.LogInformation("RabbitMQ Listener started successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to start RabbitMQ Listener");
            }
        }, stoppingToken);

        return Task.CompletedTask;
    }

    public override void Dispose()
    {
        _subscriber?.Dispose();
        base.Dispose();
    }
}