using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Managament.Models.Entities.Store;

namespace Managament.Models.Entities;

public class UserProfile : BaseEntity
{       
    public int AccountId {get; set;}
    [ForeignKey("AccountId")]
    public AccountUser? User {get; set;}
    
    // infor user
    [MaxLength(50)]
    public string FirstName { get; set; } = string.Empty;
    
    [MaxLength(50)]
    public string LastName { get; set; } = string.Empty;
    
    public DateTime? DateOfBirth { get; set; }
    
    [MaxLength(20)]
    public string? PhoneNumber { get; set; } 
    [MaxLength(255)]
    public string? Address { get; set; }
    public string? AvatarUrl { get; set; }    
    [MaxLength(100)]
    public string? JobTitle { get; set; } 
    // 4. Cấu hình (Settings) - Rất quan trọng cho SaaS
    // public bool ReceiveNotifications { get; set; } = true; 
    public string FullName => $"{LastName} {FirstName}".Trim();

    public ICollection<StoreUser> StoreUsers { get; set; } = new List<StoreUser>();
    
}
