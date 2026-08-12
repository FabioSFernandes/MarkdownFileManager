namespace FileManager.Publisher.Api;

public sealed class FileNotificationRequest
{
    public string FileName { get; set; } = string.Empty;
    public string NetworkPath { get; set; } = string.Empty;
    public string FileExtension { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSizeInBytes { get; set; }
    public DateTimeOffset LastModifiedAt { get; set; }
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

public sealed class FileNotificationResponse
{
    public string NotificationId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTimeOffset DetectedAt { get; set; }
    public string Message { get; set; } = string.Empty;
}
