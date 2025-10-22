using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace api.Models;


public class Record
{
    [Key]
    public int Id {get; set;}

    [Required]
    public string UserId { get; set; } // Foreign key (linking to User)
    [Required]
    public string WalletAddress {get; set;}
    public string Description {get; set;}

    public int Size {get; set; }

    public string Category {get; set;}

    [Required]
    public string EncryptedData { get; set; } // AES Encrypted text

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int? FolderId { get; set; }
    public Folder Folder { get; set; }

     [JsonIgnore] // Prevent circular reference
    public User User { get; set; }

     public ICollection<Tag> Tags { get; set; } = new List<Tag>();
 

}


