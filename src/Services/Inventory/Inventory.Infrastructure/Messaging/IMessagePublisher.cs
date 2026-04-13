namespace Inventory.Infrastructure.Messaging;

public interface IMessagePublisher
{
    void PublishSparePartCreated(object eventData);
    void PublishStockAdjusted(object eventData);
    void PublishLowStock(object eventData);
    void PublishSupplierCreated(object eventData);
}
