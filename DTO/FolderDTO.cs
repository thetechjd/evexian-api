using api.Models;

namespace api.DTO;
public class FolderDTO
{
    public int Id { get; set; }
     public string Name {get; set;}
    public DateTime CreatedAt {get; set;}
   
     public List<RecordDTO> Records { get; set; }
}