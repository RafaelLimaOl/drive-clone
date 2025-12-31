using DriveClone.Models;

namespace DriveClone.Interface;

public interface IFileRepository
{
    Task<FileMetadata?> GetByIdAsync(Guid id, Guid userId);
    Task<IEnumerable<FileMetadata>> GetByTypeAsync(string type, Guid userId);
    Task AddAsync(FileMetadata file);
    Task UpdateAsync(FileMetadata file);
    Task DeleteAsync(Guid id, Guid userId);
}
