using System.Collections.Generic;
using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;

namespace Hyper.Models
{
    public class My_AppContext : DbContext
    {
        public My_AppContext(DbContextOptions<My_AppContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<RawMaterial> RawMaterials { get; set; }
        public DbSet<ProductMaterial> ProductMaterials { get; set; }
        public DbSet<ProductionOrder> ProductionOrders { get; set; }
        public DbSet<InventoryTransaction> InventoryTransactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ProductMaterial : العلاقة المركبة (Product ↔ RawMaterial)
            modelBuilder.Entity<ProductMaterial>()
                .HasOne(pm => pm.Product)
                .WithMany(p => p.ProductMaterials)
                .HasForeignKey(pm => pm.ProductId)
                .OnDelete(DeleteBehavior.Restrict); // أفضل من NoAction

            modelBuilder.Entity<ProductMaterial>()
                .HasOne(pm => pm.RawMaterial)
                .WithMany(rm => rm.ProductMaterials)
                .HasForeignKey(pm => pm.RawMaterialId)
                .OnDelete(DeleteBehavior.Restrict);


            // ProductionOrder
            modelBuilder.Entity<ProductionOrder>()
                .HasOne(po => po.Product)
                .WithMany(p => p.ProductionOrders)
                .HasForeignKey(po => po.ProductId)
                .OnDelete(DeleteBehavior.Restrict);


            // InventoryTransaction: العلاقات
            modelBuilder.Entity<InventoryTransaction>()
                .HasOne(it => it.Product)
                .WithMany(p => p.InventoryTransactions)
                .HasForeignKey(it => it.ProductId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<InventoryTransaction>()
                .HasOne(it => it.RawMaterial)
                .WithMany(rm => rm.InventoryTransactions)
                .HasForeignKey(it => it.RawMaterialId)
                .OnDelete(DeleteBehavior.SetNull);


            // مهم: لازم الـ FK يكونوا Nullable في الكيانات
            // ProductId? , RawMaterialId?


            // Constraint: لازم يكون يا Product يا RawMaterial (مش الاتنين)
            modelBuilder.Entity<InventoryTransaction>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_Transaction_ProductOrMaterial",
                    "(\"ProductId\" IS NOT NULL AND \"RawMaterialId\" IS NULL) OR " +
                    "(\"ProductId\" IS NULL AND \"RawMaterialId\" IS NOT NULL)"
                ));
        }
    }
}
