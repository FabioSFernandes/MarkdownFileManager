namespace FileManager.Publisher.Api;

public interface IFileNotificationPublisher
{
    Task PublishAsync(
        FileNotificationEvent fileEvent,
        CancellationToken cancellationToken = default);
}
