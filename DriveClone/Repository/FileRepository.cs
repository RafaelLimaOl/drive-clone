using DriveClone.Data;
using DriveClone.Interface;
using DriveClone.Models;
using Microsoft.EntityFrameworkCore;

namespace DriveClone.Repository;

public class FileRepository(DataContext context) : IFileRepository
{
    private readonly DataContext _context = context;

    public async Task AddAsync(FileMetadata file)
    {
        _context.FileMetadata.Add(file);
        await _context.SaveChangesAsync();
    }

    public async Task<FileMetadata?> GetByIdAsync(Guid id, Guid userId)
        => await _context.FileMetadata
            .Where(f => f.Id == id && f.UserId == userId)
            .FirstOrDefaultAsync();

    public async Task<IEnumerable<FileMetadata>> GetByTypeAsync(string type, Guid userId)
    {
        if (type.ToLower() == "all")
            return await _context.FileMetadata.Where(f => f.UserId == userId).ToListAsync();

        return await _context.FileMetadata
            .Where(f => f.ContentType == type && f.UserId == userId)
            .ToListAsync();
    }

    public async Task UpdateAsync(FileMetadata file)
    {
        _context.FileMetadata.Update(file);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id, Guid userId)
    {
        var file = await GetByIdAsync(id, userId);
        if (file != null)
        {
            _context.FileMetadata.Remove(file);
            await _context.SaveChangesAsync();
        }
    }
}
