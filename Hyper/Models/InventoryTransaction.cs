using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Hyper.Models
{
    public class InventoryTransaction
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Type { get; set; }  // مثلاً: "PurchaseIn", "ProductionOut", "SaleOut", "ReturnIn", "Adjustment"

        public int? ProductId { get; set; }   // nullable لأن الحركة ممكن تكون على خامة فقط

        public int? RawMaterialId { get; set; } // nullable لأن الحركة ممكن تكون على منتج فقط

        [Required]
        public decimal Quantity { get; set; }  // موجب للإضافة، سالب للخصم (حسب الـ Type)

        public DateTime TransactionDate { get; set; } = DateTime.Now;

        public string Notes { get; set; }

        // Navigation
        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }

        [ForeignKey("RawMaterialId")]
        public virtual RawMaterial RawMaterial { get; set; }
    }

}
