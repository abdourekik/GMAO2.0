namespace Document.Domain.Enums;

public enum DocumentCategory
{
    Manual = 0,
    TechnicalDrawing = 1,
    SafetyDocument = 2,
    MaintenanceProcedure = 3,
    WorkOrderAttachment = 4,
    Photo = 5,
    Video = 6,
    Report = 7,
    Invoice = 8,
    Certificate = 9,
    Other = 10
}

public enum DocumentEntityType
{
    Equipment = 0,
    WorkOrder = 1,
    Inventory = 2,
    SparePart = 3,
    User = 4,
    Tenant = 5
}

public enum StorageProvider
{
    Local = 0,
    MinIO = 1,
    AzureBlob = 2,
    AWSS3 = 3
}
