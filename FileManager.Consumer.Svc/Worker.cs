using System.Text.Json;
using Azure.Messaging.EventHubs.Consumer;
using FileManager.Configuration;
using Microsoft.Extensions.Options;

namespace FileManager.Consumer.Svc;

public sealed class Worker(
    IOptions<EventHubEndpointOptions> connectionOptions,
    IOptions<EventHubTopicAuthOptions> authOptions,
    ILogger<Worker> logger) : BackgroundService
{
    private EventHubConsumerClient? consumer;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var connection = connectionOptions.Value;
        var auth = authOptions.Value;
        var credential = AzureCredentialFactory.Create(auth);

        consumer = new EventHubConsumerClient(
            connection.ConsumerGroup,
            connection.FullyQualifiedNamespace,
            auth.Topic,
            credential);

        logger.LogInformation(
            "Subscriber iniciado no Event Hub {Topic} (consumer group {ConsumerGroup}).",
            auth.Topic,
            connection.ConsumerGroup);

        try
        {
            await foreach (var partitionEvent in consumer.ReadEventsAsync(stoppingToken))
            {
                await ProcessEventAsync(partitionEvent);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Encerramento normal do host.
        }
        finally
        {
            if (consumer is not null)
            {
                await consumer.DisposeAsync();
                consumer = null;
            }
        }
    }

    private Task ProcessEventAsync(PartitionEvent partitionEvent)
    {
        try
        {
            var file = partitionEvent.Data.EventBody.ToObjectFromJson<FileNotificationEvent>()
                ?? throw new JsonException("O corpo do evento resultou em null.");

            logger.LogInformation(
                "Arquivo processado. MessageId: {MessageId}, Nome: {FileName}, Caminho: {NetworkPath}, Tamanho: {FileSize} bytes, Partition: {PartitionId}",
                partitionEvent.Data.MessageId,
                file.FileName,
                file.NetworkPath,
                file.FileSizeInBytes,
                partitionEvent.Partition.PartitionId);
        }
        catch (JsonException exception)
        {
            logger.LogError(
                exception,
                "Evento na partição {PartitionId} possui JSON inválido.",
                partitionEvent.Partition.PartitionId);
        }

        return Task.CompletedTask;
    }
}

public sealed class FileNotificationEvent
{
    public string NotificationId { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string NetworkPath { get; set; } = string.Empty;
    public string FileExtension { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSizeInBytes { get; set; }
    public DateTimeOffset LastModifiedAt { get; set; }
    public DateTimeOffset DetectedAt { get; set; }
}
