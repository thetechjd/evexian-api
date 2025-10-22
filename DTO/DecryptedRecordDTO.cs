namespace api.DTO;
public class DecryptedRecordDTO
{
    public int Id { get; set; }
    public string WalletAddress {get; set;}
    public string Description {get; set;}
    public string Data { get; set; } // Decrypted content
    public int Size {get; set;}

     public string Category { get; set; }
    public List<string> Tags { get; set; }
}