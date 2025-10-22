using api.Models;
using api.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace api.Services;

public interface IRecordService
{
    Task<Record> CreateRecordAsync(string userId,  string category, List<string> tags, string description, string data, int size);
    Task<IEnumerable<Record>> GetRecordsByUserAsync(string userId);
    Task<Record> GetRecordByIdAsync(int recordId);
    Task<bool> DeleteRecordAsync(int recordId);
    Task<bool> TransferRecordAsync(string userId, string recipientIdentifier, int recordId); // ✅ NEW: Transfer record
    Task<Record> CopyRecordAsync(string senderUserId, string recipientIdentifier, int recordId);


    Task<IEnumerable<DecryptedRecordDTO>> GetDecryptedRecordsByUserAsync(string userId);

    Task<IEnumerable<RecordDTO>> GetRecordsByIdentifierAsync(string identifier);

   Task<IEnumerable<RecordDTO>> GetAllRecordsAsync();

   Task<IEnumerable<RecordDTO>> GetRecordsByTagAsync(string tagName);
}