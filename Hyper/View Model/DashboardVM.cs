using Hyper.Models;

namespace Hyper.View_Model
{
    public class DashboardVM
    {
        public int TotalProducts { get; set; }

        public int TotalRawMaterials { get; set; }

        public int TotalProductionOrders { get; set; }

        public int TotalTransactions { get; set; }

        public List<Product> LowStockProducts { get; set; }

        public List<RawMaterial> LowStockMaterials { get; set; }

        public List<InventoryTransaction> RecentTransactions { get; set; }
    }
    //public class RecentOrder
    //{
    //    public int OrderId { get; set; }
    //    public string CustomerName { get; set; }
    //    public decimal TotalAmount { get; set; }
    //    public string Status { get; set; } // Pending, Shipped, Delivered
    //    public string OrderDate { get; set; }
    //}
}
