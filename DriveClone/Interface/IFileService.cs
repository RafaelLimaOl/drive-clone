using DriveClone.Models;

namespace DriveClone.Interface;

public interface IFileService
{
    Task<FileMetadata?> GetByIdAsync(Guid id, Guid userId);
    Task<IEnumerable<FileMetadata>> GetByTypeAsync(string type, Guid userId);
    Task<Guid> CreateAsync(IFormFile file, Guid userId);
    Task RenameAsync(Guid id, Guid userId, string newName);
    Task ShareAsync(Guid id, Guid userId, string[] emails);
    Task<byte[]> DownloadAsync(Guid id, Guid userId);
    Task DeleteAsync(Guid id, Guid userId);

}
