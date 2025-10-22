using api.Models;
using api.Repository;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


public class FolderRepository : IFolderRepository
{
    private readonly ApplicationDbContext _context;

    public FolderRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Folder> AddFolderAsync(Folder folder)
    {
        _context.Folders.Add(folder);
        await _context.SaveChangesAsync();
        return folder;
    }

    public async Task<Folder> GetFolderByIdAsync(int folderId)
{
    return await _context.Folders
        .Include(f => f.Records)
        .ThenInclude(r => r.Tags)
        .FirstOrDefaultAsync(f => f.Id == folderId);
}

   public async Task<IEnumerable<Folder>> GetFoldersByUserIdAsync(string userId)
{
    return await _context.Folders
        .Where(f => f.UserId == userId)
        .Include(f => f.Records)
        .ThenInclude(r => r.Tags)
        .ToListAsync();
}
    public async Task<bool> UpdateFolderAsync(Folder folder) // ✅ Added
    {
        _context.Folders.Update(folder);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteFolderAsync(int folderId)
    {
        var folder = await _context.Folders.FindAsync(folderId);
        if (folder == null) return false;

        _context.Folders.Remove(folder);
        await _context.SaveChangesAsync();
        return true;
    }
}
