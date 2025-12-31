namespace DriveClone.Models;

public class FileMetadata
{
    public Guid Id { get; set; } = new Guid();
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long Size { get; set; }
    public byte[] Data { get; set; } = default!;

    public Guid UserId {  get; set; } = new Guid();
    public string[]? SharedWith { get; set; }

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; }
}
