using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Integration.Domain.Entities;
using Integration.Domain.Enums;
using Integration.Infrastructure.Data;
using Integration.Infrastructure.Services;

namespace Integration.API.Services;

public class WebhookDeliveryService : BackgroundService, IWebhookDeliveryService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<WebhookDeliveryService> _logger;
    private readonly HttpClient _httpClient;

    private IConnection? _rabbitConnection;
    private IModel? _channel;
    private const string ExchangeName = "gmao_events";
    private const string QueueName = "integration_webhook_queue";

    public WebhookDeliveryService(
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration,
        ILogger<WebhookDeliveryService> logger)
    {
        _scopeFactory = scopeFactory;
        _configuration = configuration;
        _logger = logger;
        _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            ConnectRabbitMQ();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "[Integration] RabbitMQ unavailable – webhook event delivery disabled");
        }

        // Periodic retry loop: check for failed deliveries every 5 minutes
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RetryFailedDeliveriesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[Integration] Error during retry cycle");
            }

            await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
        }
    }

    private void ConnectRabbitMQ()
    {
        var factory = new ConnectionFactory
        {
            HostName = _configuration["RabbitMQ:HostName"] ?? "localhost",
            Port = int.Parse(_configuration["RabbitMQ:Port"] ?? "5672"),
            UserName = _configuration["RabbitMQ:UserName"] ?? "guest",
            Password = _configuration["RabbitMQ:Password"] ?? "guest"
        };

        _rabbitConnection = factory.CreateConnection();
        _channel = _rabbitConnection.CreateModel();

        _channel.ExchangeDeclare(ExchangeName, ExchangeType.Topic, durable: true, autoDelete: false);
        _channel.QueueDeclare(QueueName, durable: true, exclusive: false, autoDelete: false);
        _channel.QueueBind(QueueName, ExchangeName, "#");

        var consumer = new EventingBasicConsumer(_channel);
        consumer.Received += async (_, ea) =>
        {
            try
            {
                var message = Encoding.UTF8.GetString(ea.Body.ToArray());
                _logger.LogInformation("[Integration] Event received: {RoutingKey}", ea.RoutingKey);
                await ProcessEventAsync(ea.RoutingKey, message);
                _channel.BasicAck(ea.DeliveryTag, false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[Integration] Error processing event {RoutingKey}", ea.RoutingKey);
                _channel.BasicNack(ea.DeliveryTag, false, requeue: true);
            }
        };

        _channel.BasicConsume(QueueName, autoAck: false, consumer: consumer);
        _logger.LogInformation("[Integration] RabbitMQ connected – listening on queue {Queue}", QueueName);
    }

    private async Task ProcessEventAsync(string routingKey, string payload)
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<IntegrationDbContext>();

        var activeWebhooks = await context.Webhooks
            .Where(w => w.IsActive && w.Status == WebhookStatus.Active)
            .ToListAsync();

        var matched = activeWebhooks.Where(w =>
            w.Events.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Any(pattern => MatchesRoutingKey(pattern.Trim(), routingKey)))
            .ToList();

        foreach (var webhook in matched)
            await DeliverWebhookAsync(webhook.Id, routingKey, routingKey, payload);
    }

    // ── Public interface ───────────────────────────────────────────────────────

    public async Task DeliverWebhookAsync(
        Guid webhookId, string eventType, string routingKey, string payload)
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<IntegrationDbContext>();

        var webhook = await context.Webhooks.FindAsync(webhookId);
        if (webhook == null) return;

        var delivery = new WebhookDelivery
        {
            Id = Guid.NewGuid(),
            WebhookId = webhookId,
            EventType = eventType,
            RoutingKey = routingKey,
            Payload = payload,
            Status = DeliveryStatus.Delivering,
            AttemptCount = 1,
            CreatedAt = DateTime.UtcNow
        };

        context.WebhookDeliveries.Add(delivery);
        await context.SaveChangesAsync();

        var success = await AttemptDeliveryAsync(webhook, delivery, payload);
        UpdateStats(webhook, delivery, success);

        await context.SaveChangesAsync();
    }

    public async Task RetryFailedDeliveriesAsync()
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<IntegrationDbContext>();

        var due = await context.WebhookDeliveries
            .Include(d => d.Webhook)
            .Where(d => d.Status == DeliveryStatus.Retrying && d.NextRetryAt <= DateTime.UtcNow)
            .ToListAsync();

        foreach (var delivery in due)
        {
            delivery.AttemptCount++;
            var success = await AttemptDeliveryAsync(delivery.Webhook, delivery, delivery.Payload);
            UpdateStats(delivery.Webhook, delivery, success,
                isRetry: true, maxRetries: delivery.Webhook.MaxRetries);
        }

        if (due.Count > 0)
            await context.SaveChangesAsync();
    }

    // ── Helpers ────────────────────────────────────────────────────────────────

    private async Task<bool> AttemptDeliveryAsync(
        Webhook webhook, WebhookDelivery delivery, string payload)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Post, webhook.Url)
            {
                Content = new StringContent(payload, Encoding.UTF8, "application/json")
            };

            var signature = ComputeHmacSignature(payload, webhook.Secret);
            request.Headers.TryAddWithoutValidation("X-GMAO-Signature", signature);
            request.Headers.TryAddWithoutValidation("X-GMAO-Event", delivery.RoutingKey);
            request.Headers.TryAddWithoutValidation("X-GMAO-Delivery", delivery.Id.ToString());

            if (!string.IsNullOrEmpty(webhook.CustomHeaders))
            {
                var custom = JsonSerializer.Deserialize<Dictionary<string, string>>(webhook.CustomHeaders);
                if (custom != null)
                    foreach (var (k, v) in custom)
                        request.Headers.TryAddWithoutValidation(k, v);
            }

            var response = await _httpClient.SendAsync(request);
            sw.Stop();

            delivery.ResponseStatusCode = (int)response.StatusCode;
            delivery.ResponseTimeMs = (int)sw.ElapsedMilliseconds;
            delivery.ResponseBody = await response.Content.ReadAsStringAsync();
            delivery.DeliveredAt = DateTime.UtcNow;

            if (response.IsSuccessStatusCode)
            {
                delivery.Status = DeliveryStatus.Delivered;
                _logger.LogInformation("[Integration] Webhook {Id} delivered ({StatusCode})",
                    webhook.Id, (int)response.StatusCode);
                return true;
            }

            delivery.Status = DeliveryStatus.Failed;
            delivery.ErrorMessage = $"HTTP {(int)response.StatusCode}: {response.ReasonPhrase}";
            _logger.LogWarning("[Integration] Webhook {Id} got {StatusCode}", webhook.Id, (int)response.StatusCode);
            return false;
        }
        catch (Exception ex)
        {
            sw.Stop();
            delivery.Status = DeliveryStatus.Failed;
            delivery.ErrorMessage = ex.Message;
            delivery.ResponseTimeMs = (int)sw.ElapsedMilliseconds;
            _logger.LogError(ex, "[Integration] Webhook {Id} delivery exception", webhook.Id);
            return false;
        }
    }

    private void UpdateStats(
        Webhook webhook, WebhookDelivery delivery, bool success,
        bool isRetry = false, int maxRetries = 3)
    {
        webhook.TotalDeliveries++;
        webhook.LastDeliveryAt = DateTime.UtcNow;

        if (success)
        {
            webhook.SuccessfulDeliveries++;
            webhook.LastSuccessAt = DateTime.UtcNow;
        }
        else
        {
            if (isRetry && delivery.AttemptCount >= maxRetries)
            {
                delivery.Status = DeliveryStatus.Failed;
                webhook.FailedDeliveries++;
                webhook.LastFailureAt = DateTime.UtcNow;
            }
            else if (!isRetry)
            {
                // First attempt failed — schedule retry if retries allowed
                if (webhook.MaxRetries > 0)
                {
                    delivery.Status = DeliveryStatus.Retrying;
                    delivery.NextRetryAt = DateTime.UtcNow.AddSeconds(webhook.RetryDelaySeconds);
                }
                else
                {
                    webhook.FailedDeliveries++;
                    webhook.LastFailureAt = DateTime.UtcNow;
                }
            }
            else
            {
                // Retry failed but more retries remain
                delivery.NextRetryAt = DateTime.UtcNow.AddSeconds(
                    webhook.RetryDelaySeconds * delivery.AttemptCount);
            }
        }
    }

    private static string ComputeHmacSignature(string payload, string secret)
    {
        var keyBytes = Encoding.UTF8.GetBytes(secret);
        var payloadBytes = Encoding.UTF8.GetBytes(payload);
        using var hmac = new HMACSHA256(keyBytes);
        return "sha256=" + Convert.ToHexString(hmac.ComputeHash(payloadBytes)).ToLower();
    }

    private static bool MatchesRoutingKey(string pattern, string routingKey)
    {
        if (pattern == "#") return true;
        if (pattern == routingKey) return true;
        return MatchParts(pattern.Split('.'), routingKey.Split('.'), 0, 0);
    }

    private static bool MatchParts(string[] p, string[] k, int pi, int ki)
    {
        if (pi == p.Length && ki == k.Length) return true;
        if (pi == p.Length || ki == k.Length) return false;
        if (p[pi] == "#")
            return MatchParts(p, k, pi + 1, ki) || MatchParts(p, k, pi, ki + 1);
        if (p[pi] == "*" || p[pi] == k[ki])
            return MatchParts(p, k, pi + 1, ki + 1);
        return false;
    }

    public override void Dispose()
    {
        _channel?.Close();
        _rabbitConnection?.Close();
        _httpClient.Dispose();
        base.Dispose();
    }
}
