namespace Integration.Domain.Enums;

public enum WebhookStatus
{
    Active = 0,
    Inactive = 1,
    Suspended = 2,
    Failed = 3
}

public enum DeliveryStatus
{
    Pending = 0,
    Delivering = 1,
    Delivered = 2,
    Failed = 3,
    Retrying = 4,
    Cancelled = 5
}

public enum IntegrationType
{
    Webhook = 0,
    Email = 1,
    SMS = 2,
    Api = 3,
    FileExport = 4
}

public enum ExportFormat
{
    CSV = 0,
    Excel = 1,
    PDF = 2,
    JSON = 3
}
