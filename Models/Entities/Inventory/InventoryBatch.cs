using System;
using System.ComponentModel.DataAnnotations;

namespace Managament.Models.Entities.Inventory;

public class InventoryBatch: BaseEntity
{
    public int ProductId { get; set; }

    public string BatchCode { get; set; } = null!; 
    public decimal QuantityOriginal { get; set; }
    public decimal QuantityRemaining { get; set; } 

    public decimal ImportPrice { get; set; } 
    public DateTime ExpiryDate { get; set; } 
    public DateTime ImportDate { get; set; } = DateTime.Now;
}
