using FileManager.Publisher.Api;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.AddEventHubOptions();

builder.Services.AddSingleton<IFileNotificationPublisher, FileNotificationPublisher>();

var app = builder.Build();
app.MapDefaultEndpoints();

app.MapPost("/api/file-notifications", async (
    FileNotificationRequest request,
    IFileNotificationPublisher publisher,
    ILogger<Program> logger,
    CancellationToken cancellationToken) =>
{
    var fileEvent = new FileNotificationEvent
    {
        NotificationId = Guid.NewGuid().ToString(),
        FileName = request.FileName,
        NetworkPath = request.NetworkPath,
        FileExtension = request.FileExtension,
        ContentType = request.ContentType,
        FileSizeInBytes = request.FileSizeInBytes,
        LastModifiedAt = request.LastModifiedAt,
        DetectedAt = DateTimeOffset.UtcNow
    };

    await publisher.PublishAsync(fileEvent, cancellationToken);

    logger.LogInformation(
        "Notificação do arquivo {FileName} publicada no Event Hub.",
        fileEvent.FileName);

    return Results.Created(
        $"/api/file-notifications/{fileEvent.NotificationId}",
        new FileNotificationResponse
        {
            NotificationId = fileEvent.NotificationId,
            Status = "Published",
            DetectedAt = fileEvent.DetectedAt,
            Message = "File notification published successfully to Event Hub"
        });
});

app.Run();
