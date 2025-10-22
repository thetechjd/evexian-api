using System.Collections.Generic;
using System.Threading.Tasks;
using api.Models;

public interface ITagRepository
{
    Task<Tag> GetByNameAsync(string name);
    Task<List<Tag>> GetByNamesAsync(IEnumerable<string> names);
    Task<Tag> AddAsync(Tag tag);
}
