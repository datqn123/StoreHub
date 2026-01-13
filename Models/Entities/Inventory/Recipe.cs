using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Managament.Models.Entities.Inventory.Entities;

namespace Managament.Models.Entities.Inventory;

public class Recipe: BaseEntity
{
    public int ProductId { get; set; } // Món thành phẩm (VD: Phở)
    [ForeignKey("ProductId")]
    public Product Product { get; set; } = null!;

    public int MaterialId { get; set; } // Nguyên liệu (VD: Thịt)
    [ForeignKey("MaterialId")]
    public Product Material { get; set; }= null!;

    public decimal QuantityRequired { get; set; } // Cần bao nhiêu cho 1 đơn vị thành phẩm
}
