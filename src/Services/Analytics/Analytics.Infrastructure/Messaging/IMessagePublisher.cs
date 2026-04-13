namespace Analytics.Infrastructure.Messaging;

public interface IMessagePublisher
{
    void PublishEvent<T>(string routingKey, T eventData) where T : class;
}
