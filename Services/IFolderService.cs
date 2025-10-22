using api.Models;
using api.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace api.Services
{
    public interface IFolderService
    {
        Task<Folder> CreateFolderAsync(string userId, string name);
        Task<IEnumerable<FolderDecryptedDTO>> GetFoldersByUserAsync(string userId);
        Task<FolderDTO> GetFolderByIdAsync(int folderId);
        Task<bool> UpdateFolderAsync(Folder folder);
        Task<bool> DeleteFolderAsync(int folderId);

        /// <summary>
        /// Moves a record to the specified folder (or removes from folder if null).
        /// </summary>
        Task<bool> MoveRecordToFolderAsync(string userId, int recordId, int? targetFolderId);
    }
}
