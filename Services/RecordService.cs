using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using api.Models;
using api.Repository;
using api.Utils;
using api.DTO;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace api.Services;

public class RecordService : IRecordService
{
    private readonly IRecordRepository _recordRepository;
    private readonly IUserRepository _userRepository;
private readonly ITagRepository _tagRepository;

public RecordService(IRecordRepository recordRepository, IUserRepository userRepository, ITagRepository tagRepository)
{
    _recordRepository = recordRepository;
    _userRepository = userRepository;
    _tagRepository = tagRepository;
}

    public async Task<Record> CreateRecordAsync(string userId, string category, List<string> tags, string description, string data, int size)
    {
        var user = _userRepository.GetById(userId);
        if (user == null)
            throw new Exception("User not found");

        string iv = AESEncryptionHelper.GenerateIV();
        string encryptedData = AESEncryptionHelper.Encrypt(data, user.WalletAddress, iv);

        var tagEntities = new List<Tag>();

foreach (var tagName in tags)
{
    if (tagName == "Sell") continue;

    var existingTag = await _tagRepository.GetByNameAsync(tagName);
    if (existingTag != null)
    {
        tagEntities.Add(existingTag);
    }
    else
    {
        var newTag = await _tagRepository.AddAsync(new Tag { Name = tagName });
        tagEntities.Add(newTag);
    }
}

        var record = new Record
        {
            UserId = userId,
            Description = description,
            WalletAddress = user.WalletAddress,
            EncryptedData = encryptedData + ":" + iv,
            Category = category,
            Size = size,
            Tags = tagEntities
            
        };

        return await _recordRepository.AddRecordAsync(record);
    }

    public async Task<IEnumerable<Record>> GetRecordsByUserAsync(string userId)
    {
        return await _recordRepository.GetRecordsByUserIdAsync(userId);
    }

    public async Task<Record> GetRecordByIdAsync(int recordId)
    {
        return await _recordRepository.GetRecordByIdAsync(recordId);
    }

    public async Task<bool> DeleteRecordAsync(int recordId)
    {
        return await _recordRepository.DeleteRecordAsync(recordId);
    }

   public async Task<bool> TransferRecordAsync(string senderUserId, string recipientIdentifier, int recordId)
{
    var sender = _userRepository.GetById(senderUserId);
    var recipient = _userRepository.GetByWalletAddressOrEmail(recipientIdentifier);

    if (sender == null || recipient == null)
        throw new Exception("Sender or recipient not found");

    var record = await _recordRepository.GetRecordByIdAsync(recordId);
    if (record == null || record.UserId != senderUserId)
        throw new Exception("Record not found or unauthorized");

    string oldIV = record.EncryptedData.Split(":")[1];
    string decryptedData = AESEncryptionHelper.Decrypt(record.EncryptedData.Split(":")[0], sender.WalletAddress, oldIV);

    string newIV = AESEncryptionHelper.GenerateIV();
    string newEncryptedData = AESEncryptionHelper.Encrypt(decryptedData, recipient.WalletAddress, newIV);

    record.UserId = recipient.Id;
    record.WalletAddress = recipient.WalletAddress;
    record.EncryptedData = newEncryptedData + ":" + newIV;


    return await _recordRepository.UpdateRecordAsync(record);
}

public async Task<Record> CopyRecordAsync(string senderUserId, string recipientIdentifier, int recordId)
{
    var sender = _userRepository.GetById(senderUserId);
    var recipient = _userRepository.GetByWalletAddressOrEmail(recipientIdentifier);

    if (sender == null || recipient == null)
        throw new Exception("Sender or recipient not found");

   var record = await _recordRepository.GetRecordByIdAsync(recordId);
if (record == null)
    throw new Exception("Record not found");

bool isCopyable = record.Tags.Any(t => string.Equals(t.Name, "Sell", StringComparison.OrdinalIgnoreCase));

if (!isCopyable)
    throw new Exception("You are not authorized to copy this record.");
    // Decrypt original
    string[] parts = record.EncryptedData.Split(":");
    string encryptedData = parts[0];
    string iv = parts[1];
    string decryptedData = AESEncryptionHelper.Decrypt(encryptedData, sender.WalletAddress, iv);

    // Re-encrypt for recipient
    string newIV = AESEncryptionHelper.GenerateIV();
    string newEncryptedData = AESEncryptionHelper.Encrypt(decryptedData, recipient.WalletAddress, newIV);

    var copiedRecord = new Record
    {
        UserId = senderUserId,
        WalletAddress = recipient.WalletAddress,
        Description = record.Description,
        EncryptedData = newEncryptedData + ":" + newIV,
        CreatedAt = DateTime.UtcNow,
        Category = record.Category,
        Size = record.Size,
        Tags = record.Tags
    .Where(t => !string.Equals(t.Name, "Sell", StringComparison.OrdinalIgnoreCase))
    .Select(t => new Tag { Name = t.Name })
    .ToList()
    };

    return await _recordRepository.AddRecordAsync(copiedRecord);
}


public async Task<IEnumerable<DecryptedRecordDTO>> GetDecryptedRecordsByUserAsync(string userId)
{
    var user = _userRepository.GetById(userId);
    if (user == null)
        throw new Exception("User not found");

    var records = await _recordRepository.GetRecordsByUserIdAsync(userId);

    return records.Select(record =>
    {
        try
        {
            string[] parts = record.EncryptedData.Split(":");
            string encryptedData = parts[0];
            string iv = parts[1];

            string decryptedData = AESEncryptionHelper.Decrypt(encryptedData, user.WalletAddress, iv);

            return new DecryptedRecordDTO
            {
                Id = record.Id,
                WalletAddress = record.WalletAddress,
                Description = record.Description,
                Data = decryptedData,
                Category = record.Category,
                Size = record.Size,
                Tags = record.Tags.Select(t => t.Name).ToList()
            };
        }
        catch (Exception)
        {
            return null; // If decryption fails, return null or handle error
        }
    }).Where(r => r != null).ToList();
}

public async Task<IEnumerable<RecordDTO>> GetRecordsByIdentifierAsync(string identifier)
{
    var user = _userRepository.GetByWalletAddressOrEmail(identifier);
    if (user == null)
        throw new Exception("User not found");

    var records = await _recordRepository.GetRecordsByUserIdAsync(user.Id);

    return records.Select(record => new RecordDTO
    {
        Id = record.Id,
        WalletAddress = record.WalletAddress,
        Description = record.Description,
        Data = record.EncryptedData,
        Category = record.Category,
        Size = record.Size,
        Tags = record.Tags.Select(t => t.Name).ToList()
       

    }).ToList();
}

public async Task<IEnumerable<RecordDTO>> GetAllRecordsAsync()
{
    var records = await _recordRepository.GetAllRecordsAsync();

    return records.Select(record => new RecordDTO
    {
        Id = record.Id,
        WalletAddress = record.WalletAddress,
        Description = record.Description,
        Data = record.EncryptedData,
        Category = record.Category,
        Size = record.Size,
        Tags = record.Tags.Select(t => t.Name).ToList()
    }).ToList();
}

public async Task<IEnumerable<RecordDTO>> GetRecordsByTagAsync(string tagName)
{
    var records = await _recordRepository.GetRecordsByTagAsync(tagName);

    return records.Select(record => new RecordDTO
    {
        Id = record.Id,
        WalletAddress = record.WalletAddress,
        Description = record.Description,
        Data = record.EncryptedData,
        Category = record.Category,
        Size = record.Size,
        Tags = record.Tags.Select(t => t.Name).ToList()
    }).ToList();
}


}