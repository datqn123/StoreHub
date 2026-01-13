using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Managament.Models.Entities;

public class RefreshToken
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int id {get; set;}

    public int UserId {get; set;}
    [ForeignKey("UserId")]
    public AccountUser User {get; set;}
    public string Token { get; set; } 
    public string JwtId { get; set; } 
    public bool IsUsed { get; set; } 
    public bool IsRevoked { get; set; } 
    public DateTime AddedDate { get; set; }
    public DateTime ExpiryDate { get; set; }

}
