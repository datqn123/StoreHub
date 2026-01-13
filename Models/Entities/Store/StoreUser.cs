using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Managament.Models.Entities.User;

namespace Managament.Models.Entities.Store;

public class StoreUser
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }
    [ForeignKey("UserId")]
    public UserProfile User { get; set; } = null!;

    public int StoreId { get; set; }
    [ForeignKey("StoreId")]
    public StoreDetail Store { get; set; } = null!;

    // Role của User NÀY tại Store NÀY
    public UserRole Role { get; set; } 

    public bool IsDeleted {get; set;} = false;
    public DateTime? DeletedAt {get; set;}
    public bool IsActive { get; set; } = true; // Nhân viên còn làm việc không?
}
