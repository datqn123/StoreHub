using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Managament.Models.Entities.Store;

namespace Managament.Models.Entities.Inventory.Entities
{

    public class Product : BaseEntity
    {
        [Required]
        public string Name { get; set; } = null!;
        public string Sku { get; set; } = null!;
        public ProductType Type { get; set; }
        public string BaseUnit { get; set; } = null!;
        public decimal? SellingPrice { get; set; }

        [ForeignKey("StoreId")]
        public StoreDetail Store {get; set;}

        // Navigation properties
        public ICollection<Recipe> IngredientRecipes { get; set; } = new List<Recipe>();
        public ICollection<InventoryBatch> Batches { get; set; } = new List<InventoryBatch>();
    }
}

