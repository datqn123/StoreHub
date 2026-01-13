using System;
using System.ComponentModel.DataAnnotations;
using Managament.Models.Entities.Inventory.Entities;

namespace Managament.Models.Entities.Store;

public class StoreDetail
{
    [Key]
    public int Id { get; set; } // Đây chính là StoreId mà các bảng khác tham chiếu tới

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!; // Tên quán: "Phở Cồ", "Xưởng May A"

    public StoreType BusinessType { get; set; } // Đặc điểm kinh doanh

    [MaxLength(200)]
    public string? Address { get; set; }

    public string? Phone { get; set; }

    public ICollection<Product> Products {get; set;} = new List<Product>();

    // Cờ trạng thái: Đang hoạt động hay bị khoá
    public bool IsActive { get; set; } = true;

    public DateTime OpenTime {get; set;}
    public DateTime CloseTime {get; set;}
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Property: Một Store có nhiều nhân viên/User liên kết
    public ICollection<StoreUser> StoreUsers { get; set; } = new List<StoreUser>();

    // --- SOFT DELETE ---
    public bool IsDeleted { get; set; } = false; // Mặc định là False (Chưa xoá)
    public DateTime? DeletedAt { get; set; }
}
