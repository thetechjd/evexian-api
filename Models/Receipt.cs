using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace api.Models;

public enum TransactionType
{
    Sent,
    Received
}

public class Receipt
{
    [Key]
    public int Id {get; set;}

    [Required]
    public int Amount {get; set;}

    [Required]
    public long Date {get; set;}

    [Required]
    public string WalletAddress {get; set;}

    [Required]
    public TransactionType TransactionType {get; set;}

    [Required]
    public string UserId {get; set;}

    [ForeignKey("UserId")]
    public User User {get; set;}

}