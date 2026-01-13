using Managament.Models.Entities;
using Managament.Models.Entities.Inventory;
using Managament.Models.Entities.Inventory.Entities;
using Managament.Models.Entities.Store;
using Microsoft.EntityFrameworkCore;
namespace Managament.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<AccountUser> accountUsers { get; set; }
        public DbSet<RefreshToken> refreshTokens { get; set; }
        public DbSet<UserProfile> userProfiles { get; set; }
        public DbSet<Product> products { get; set; }
        public DbSet<InventoryBatch> inventoryBatches { get; set; }
        public DbSet<InventoryTransaction> inventoryTransactions { get; set; }
        public DbSet<Recipe> recipes { get; set; }
        public DbSet<StoreDetail> storeDetails { get; set; }
        public DbSet<StoreUser> storeUsers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<AccountUser>()
                .HasOne(a => a.UserProfile)
                .WithOne(p => p.User)
                .HasForeignKey<UserProfile>(p => p.AccountId)
                .OnDelete(DeleteBehavior.Cascade);
            // 1. Một Recipe thuộc về 1 Product (Món ăn)
            modelBuilder.Entity<Recipe>()
                .HasOne(r => r.Product)
                .WithMany(p => p.IngredientRecipes) // Map với list IngredientRecipes bên Product
                .HasForeignKey(r => r.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // 2. Một Recipe cần 1 Material (Nguyên liệu)
            modelBuilder.Entity<Recipe>()
                .HasOne(r => r.Material)
                .WithMany() // <--- QUAN TRỌNG: Để trống cái này!
                            // Nghĩa là: Từ Nguyên liệu không cần biết nó đang nằm trong công thức nào.
                            // Giúp cắt đứt vòng luẩn quẩn của EF Core.
                .HasForeignKey(r => r.MaterialId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
