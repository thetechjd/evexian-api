using System.Collections.Generic;
using System.Threading.Tasks;
using api.Models;

public interface IFolderRepository
{
    Task<Folder> AddFolderAsync(Folder folder);
    Task<Folder> GetFolderByIdAsync(int id);
    Task<IEnumerable<Folder>> GetFoldersByUserIdAsync(string userId);
     Task<bool> UpdateFolderAsync(Folder folder);    
     Task<bool> DeleteFolderAsync(int id);
}
