using System;
using System.ComponentModel.DataAnnotations;
using Managament.Models.Entities.Inventory;

namespace Managament.DTO.Request;

public class ProductRequest
{
    [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
    [MaxLength(200, ErrorMessage = "Tên sản phẩm tối đa 200 ký tự")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Mã SKU không được để trống")]
    [MaxLength(50, ErrorMessage = "Mã SKU tối đa 50 ký tự")]
    public string Sku { get; set; } = null!;

    [Required(ErrorMessage = "Bạn chưa có cửa hàng")]
    public int StoreId { get; set; }

    [Required(ErrorMessage = "Loại sản phẩm là bắt buộc")]
    // 0: Material, 1: Product
    public ProductType Type { get; set; }

    [Required(ErrorMessage = "Đơn vị tính không được để trống")]
    [MaxLength(20, ErrorMessage = "Đơn vị tính tối đa 20 ký tự")]
    public string BaseUnit { get; set; } = null!; // vd: kg, cái, hộp

    [Range(0, double.MaxValue, ErrorMessage = "Giá bán không được nhỏ hơn 0")]
    
    public decimal? SellingPrice { get; set; }
}
