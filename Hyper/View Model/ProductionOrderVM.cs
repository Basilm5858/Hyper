using Hyper.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Hyper.View_Model
{
    public class ProductionOrderVM
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int QuantityToProduce { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, InProgress, Completed, Cancelled
        public DateTime StartDate { get; set; } = DateTime.Now;

        public DateTime? EndDate { get; set; }

        public string? Notes { get; set; }
        public List<Product> Products { get; set; } = new List<Product>();
    }
}
