using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace api.Models;

public class User : IdentityUser
{
   

    [Required]
    public decimal Balance {get; set;}

    [Required]
    public string WalletAddress {get; set;}

    public ICollection<Receipt> Receipts {get; set;}

    public ICollection<Record> Records {get; set;} = new List<Record>();
    public ICollection<Folder> Folders { get; set; } = new List<Folder>();

}