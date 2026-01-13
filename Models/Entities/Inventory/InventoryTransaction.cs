using System;
using System.ComponentModel.DataAnnotations;
using Managament.Models.Entities.Inventory.Entities;

namespace Managament.Models.Entities.Inventory;

public class InventoryTransaction: BaseEntity
{
    public int BatchId { get; set; }
    public TransactionType Type { get; set; }
    public decimal QuantityChange { get; set; } // Số âm (-) hoặc dương (+)
    public int? RefId { get; set; } // ID đơn hàng hoặc ID lệnh sản xuất
}
