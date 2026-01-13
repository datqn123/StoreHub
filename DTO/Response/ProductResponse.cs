using System;

namespace Managament.DTO.Response;

public class ProductResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Sku { get; set; } = null!;

    // Trả về string (vd: "Material", "Product") cho FE dễ hiển thị
    public string Type { get; set; } = null!;

    public int StoreId {get; set;}
    public string BaseUnit { get; set; } = null!;
    public decimal SellingPrice { get; set; }

    // Thêm thông tin từ BaseEntity (nếu cần)
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; } // Nếu BaseEntity có IsActive
}
