namespace api.DTO;
public class FolderDecryptedDTO
{
    public int Id { get; set; }
    public string Name { get; set; }
    public DateTime CreatedAt { get; set; }

    public List<DecryptedRecordDTO> Records { get; set; }
}