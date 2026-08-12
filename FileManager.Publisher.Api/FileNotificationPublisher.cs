using Azure.Messaging.EventHubs;
using Azure.Messaging.EventHubs.Producer;
using FileManager.Configuration;
using Microsoft.Extensions.Options;

namespace FileManager.Publisher.Api;

public sealed class FileNotificationPublisher : IFileNotificationPublisher, IAsyncDisposable
{
    private readonly EventHubProducerClient producer;

    public FileNotificationPublisher(
        IOptions<EventHubEndpointOptions> connectionOptions,
        IOptions<EventHubTopicAuthOptions> authOptions)
    {
        var connection = connectionOptions.Value;
        var auth = authOptions.Value;
        var credential = AzureCredentialFactory.Create(auth);

        producer = new EventHubProducerClient(
            connection.FullyQualifiedNamespace,
            auth.Topic,
            credential);
    }

    public async Task PublishAsync(
        FileNotificationEvent fileCreateEvent,
        CancellationToken cancellationToken = default)
    {
        var eventData = new EventData(BinaryData.FromObjectAsJson(fileCreateEvent))
        {
            ContentType = "application/json",
            MessageId = fileCreateEvent.NotificationId
        };

        using var batch = await producer.CreateBatchAsync(cancellationToken);
        if (!batch.TryAdd(eventData))
        {
            throw new InvalidOperationException(
                "O evento excedeu o tamanho máximo do batch do Event Hub.");
        }

        await producer.SendAsync(batch, cancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        await producer.DisposeAsync();
    }
}
