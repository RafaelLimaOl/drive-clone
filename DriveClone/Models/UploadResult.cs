namespace DriveClone.Models;

public class UploadResult(bool success, string message, FileMetadata? metadata = null)
{
    public bool Success { get; } = success;
    public string Message { get; } = message;
    public FileMetadata? Metadata { get; } = metadata;
}
