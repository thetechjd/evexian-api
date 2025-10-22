using api.Models;
using api.Repository;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class RecordRepository : IRecordRepository
{
    private readonly ApplicationDbContext _context;

    public RecordRepository(ApplicationDbContext context)
    {
        _context = context;
    }

     public async Task<IEnumerable<Record>> GetAllRecordsAsync() // New method
    {
        return await _context.Records
        .Include(r => r.Tags)
        .ToListAsync();
    }

    public async Task<Record> AddRecordAsync(Record record)
    {
        _context.Records.Add(record);
        await _context.SaveChangesAsync();
        return record;
    }

    public async Task<Record> GetRecordByIdAsync(int recordId)
    {
        return await _context.Records
        .Include(r => r.Tags)
        .FirstOrDefaultAsync(r => r.Id == recordId);
    }

    public async Task<IEnumerable<Record>> GetRecordsByUserIdAsync(string userId)
    {
        return await _context.Records
            .Include(r => r.Tags)
            .Where(r => r.UserId == userId)
            .ToListAsync();
    }

    public async Task<bool> DeleteRecordAsync(int recordId)
    {
        var record = await _context.Records.FindAsync(recordId);
        if (record == null)
        {
            return false;
        }

        _context.Records.Remove(record);
        await _context.SaveChangesAsync();
        return true;
    }

     public async Task<bool> UpdateRecordAsync(Record record)
    {
        _context.Records.Update(record); // Marks entity as modified
        await _context.SaveChangesAsync(); // Save changes to DB
        return true;
    }

    public async Task<IEnumerable<Record>> GetRecordsByTagAsync(string tagName)
{
    return await _context.Records
        .Include(r => r.Tags)
        .Where(r => r.Tags.Any(t => t.Name.ToLower() == tagName.ToLower()))
        .ToListAsync();
}

}
