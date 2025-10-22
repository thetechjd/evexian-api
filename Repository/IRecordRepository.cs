using api.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IRecordRepository
{
    Task<Record> AddRecordAsync(Record record);
    Task<IEnumerable<Record>> GetRecordsByUserIdAsync(string userId);
    Task<Record> GetRecordByIdAsync(int recordId);
    Task<bool> DeleteRecordAsync(int recordId);
    Task<bool> UpdateRecordAsync(Record record);
     Task<IEnumerable<Record>> GetAllRecordsAsync();
     Task<IEnumerable<Record>> GetRecordsByTagAsync(string tagName);

}
