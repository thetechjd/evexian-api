using api.Models;
using api.Repository;
using api.DTO;
using api.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Services
{
    public class FolderService : IFolderService
    {
        private readonly IFolderRepository _folderRepository;
        private readonly IRecordRepository _recordRepository;
        private readonly IUserRepository _userRepository;

        public FolderService(
            IFolderRepository folderRepository,
            IRecordRepository recordRepository,
            IUserRepository userRepository)
        {
            _folderRepository = folderRepository;
            _recordRepository = recordRepository;
            _userRepository = userRepository;
        }

        public async Task<Folder> CreateFolderAsync(string userId, string name)
        {
            var user = _userRepository.GetById(userId);
            if (user == null)
                throw new Exception("User not found");

            var folder = new Folder
            {
                Name = name,
                UserId = userId
            };

            return await _folderRepository.AddFolderAsync(folder);
        }

   public async Task<IEnumerable<FolderDecryptedDTO>> GetFoldersByUserAsync(string userId)
{
    var user = _userRepository.GetById(userId);
    if (user == null)
        throw new Exception("User not found");

    var folders = await _folderRepository.GetFoldersByUserIdAsync(userId);

    return folders.Select(folder => new FolderDecryptedDTO
    {
        Id = folder.Id,
        Name = folder.Name,
        CreatedAt = folder.CreatedAt,
        Records = folder.Records?.Select(record =>
        {
            try
            {
                var parts = record.EncryptedData.Split(":");
                var encrypted = parts[0];
                var iv = parts[1];
                var decrypted = AESEncryptionHelper.Decrypt(encrypted, user.WalletAddress, iv);

                return new DecryptedRecordDTO
                {
                    Id = record.Id,
                    WalletAddress = record.WalletAddress,
                    Description = record.Description,
                    Data = decrypted,
                    Category = record.Category,
                    Tags = record.Tags?.Select(t => t.Name).ToList(),
                    Size = record.Size
                };
            }
            catch
            {
                return null; // optionally log failed decryption
            }
        }).Where(dto => dto != null).ToList()
    }).ToList();
}

     public async Task<FolderDTO> GetFolderByIdAsync(int folderId)
{
    var folder = await _folderRepository.GetFolderByIdAsync(folderId);

    if (folder == null)
        return null;

    return new FolderDTO
    {
        Id = folder.Id,
        Name = folder.Name,
        CreatedAt = folder.CreatedAt,
        Records = folder.Records.Select(r => new RecordDTO
        {
            Id = r.Id,
            WalletAddress = r.WalletAddress,
            Description = r.Description,
            Data = r.EncryptedData, // Encrypted
            Category = r.Category,
            Size = r.Size,
            Tags = r.Tags.Select(t => t.Name).ToList()
        }).ToList()
    };
}
        public async Task<bool> UpdateFolderAsync(Folder folder)
        {
            return await _folderRepository.UpdateFolderAsync(folder);
        }

        public async Task<bool> DeleteFolderAsync(int folderId)
        {
            return await _folderRepository.DeleteFolderAsync(folderId);
        }

        public async Task<bool> MoveRecordToFolderAsync(string userId, int recordId, int? targetFolderId)
        {
            var user = _userRepository.GetById(userId);
            if (user == null)
                throw new Exception("User not found");

            var record = await _recordRepository.GetRecordByIdAsync(recordId);
            if (record == null)
                throw new Exception("Record not found");

            if (record.UserId != userId)
                throw new Exception("Unauthorized: You do not own this record");

            if (targetFolderId.HasValue)
            {
                var folder = await _folderRepository.GetFolderByIdAsync(targetFolderId.Value);
                if (folder == null || folder.UserId != userId)
                    throw new Exception("Target folder not found or not owned by the user");

                record.FolderId = targetFolderId.Value;
            }
            else
            {
                // Detach from folder
                record.FolderId = null;
            }

            return await _recordRepository.UpdateRecordAsync(record);
        }
    }
}
