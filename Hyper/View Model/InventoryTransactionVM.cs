using Hyper.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Hyper.View_Model
{
    public class InventoryTransactionVM
    {
        public int Id { get; set; }
        public string Type { get; set; }  // مثلاً: "PurchaseIn", "ProductionOut", "SaleOut", "ReturnIn", "Adjustment"

        public int? ProductId { get; set; }   // nullable لأن الحركة ممكن تكون على خامة فقط

        public int? RawMaterialId { get; set; } // nullable لأن الحركة ممكن تكون على منتج فقط
        public decimal Quantity { get; set; }  // موجب للإضافة، سالب للخصم (حسب الـ Type)

        public DateTime TransactionDate { get; set; } = DateTime.Now;

        public string Notes { get; set; }
        public List<Product> Products { get; set; } = new List<Product>();
        public  List<RawMaterial> RawMaterials { get; set; } = new List<RawMaterial>();
    }
}
