using Microsoft.AspNetCore.SignalR;
using MongoDB.Driver;
using Notification.API.Hubs;
using Notification.API.Models;

namespace Notification.API.Services;

public class NotificationRepository
{
    private readonly IMongoCollection<NotificationMessage>? _notifications;
    private readonly IHubContext<NotificationHub> _hubContext;

    public NotificationRepository(IConfiguration configuration, IHubContext<NotificationHub> hubContext)
    {
        _hubContext = hubContext;
        var connectionString = configuration["MongoDB:ConnectionString"];
        var databaseName = configuration["MongoDB:DatabaseName"];

        try
        {
            var client = new MongoClient(connectionString);
            var database = client.GetDatabase(databaseName);
            _notifications = database.GetCollection<NotificationMessage>("notifications");
        }
        catch { /* MongoDB unavailable - queries return empty results */ }
    }

    public async Task SaveAsync(NotificationMessage notification)
    {
        if (_notifications == null) return;
        await _notifications.InsertOneAsync(notification);

        // Push real-time notification to the tenant group via SignalR
        try
        {
            await _hubContext.Clients.Group($"tenant-{notification.TenantId}")
                .SendAsync("ReceiveNotification", new
                {
                    id        = notification.Id,
                    message   = notification.Message,
                    type      = notification.EventType,
                    createdAt = notification.ReceivedAt
                });

            var newCount = await GetUnreadCountAsync(notification.TenantId);
            await SendUnreadCountAsync(notification.TenantId, (int)newCount);
        }
        catch { /* SignalR failure must never crash the save operation */ }
    }

    public async Task SendUnreadCountAsync(Guid tenantId, int count)
    {
        try
        {
            await _hubContext.Clients.Group($"tenant-{tenantId}")
                .SendAsync("UnreadCountUpdated", count);
        }
        catch { }
    }

    public async Task<List<NotificationMessage>> GetAllAsync(Guid tenantId)
    {
        if (_notifications == null) return [];
        try
        {
            return await _notifications
                .Find(n => n.TenantId == tenantId)
                .SortByDescending(n => n.ReceivedAt)
                .ToListAsync();
        }
        catch { return []; }
    }

    public async Task<List<NotificationMessage>> GetUnreadAsync(Guid tenantId)
    {
        if (_notifications == null) return [];
        try
        {
            return await _notifications
                .Find(n => n.TenantId == tenantId && !n.IsRead)
                .SortByDescending(n => n.ReceivedAt)
                .ToListAsync();
        }
        catch { return []; }
    }

    public async Task MarkAsReadAsync(string id)
    {
        if (_notifications == null) return;
        try
        {
            var update = Builders<NotificationMessage>.Update.Set(n => n.IsRead, true);
            await _notifications.UpdateOneAsync(n => n.Id == id, update);
        }
        catch { }
    }

    public async Task<long> GetUnreadCountAsync(Guid tenantId)
    {
        if (_notifications == null) return 0;
        try
        {
            return await _notifications
                .CountDocumentsAsync(n => n.TenantId == tenantId && !n.IsRead);
        }
        catch { return 0; }
    }
}