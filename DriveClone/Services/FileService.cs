using DriveClone.Interface;
using DriveClone.Models;

namespace DriveClone.Services;
public class FileService(IFileRepository repo) : IFileService
{
    private readonly IFileRepository _repo = repo;

    public async Task<Guid> CreateAsync(IFormFile file, Guid userId)
    {
        using var ms = new MemoryStream();
        await file.CopyToAsync(ms);

        var meta = new FileMetadata
        {
            Id = Guid.NewGuid(),
            FileName = file.FileName,
            ContentType = file.ContentType,
            Size = file.Length,
            UserId = userId,
            Data = ms.ToArray(),
            UpdatedAt = DateTime.UtcNow
        };

        await _repo.AddAsync(meta);
        return meta.Id;
    }

    public async Task<IEnumerable<FileMetadata>> GetByTypeAsync(string type, Guid userId)
        => await _repo.GetByTypeAsync(type, userId);

    public async Task<FileMetadata?> GetByIdAsync(Guid id, Guid userId)
        => await _repo.GetByIdAsync(id, userId);

    public async Task RenameAsync(Guid id, Guid userId, string newName)
    {
        var file = await GetByIdAsync(id, userId)
            ?? throw new UnauthorizedAccessException("This file do not pertect the user.");

        file.FileName = newName;
        file.UpdatedAt = DateTime.UtcNow;

        await _repo.UpdateAsync(file);
    }

    public async Task ShareAsync(Guid id, Guid userId, string[] emails)
    {
        var file = await GetByIdAsync(id, userId)
            ?? throw new UnauthorizedAccessException("This file do not pertect the user.");

        file.SharedWith = emails;
        file.UpdatedAt = DateTime.UtcNow;

        await _repo.UpdateAsync(file);

        // TODO: Send File by EMAIL Service
        //await _email.SendAsync(emails,
        //    $"File: {file.FileName}",
        //    $"Your file has been shared. Id: {file.Id}");
    }

    public async Task<byte[]> DownloadAsync(Guid id, Guid userId)
    {
        var file = await GetByIdAsync(id, userId)
            ?? throw new UnauthorizedAccessException("This file do not pertect the user.");

        return file.Data;
    }

    public async Task DeleteAsync(Guid id, Guid userId)
        => await _repo.DeleteAsync(id, userId);
}
