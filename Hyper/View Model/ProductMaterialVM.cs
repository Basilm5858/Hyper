using Hyper.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Hyper.View_Model
{
    public class ProductMaterialVM
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int RawMaterialId { get; set; }
        public decimal QuantityRequired { get; set; }  // كمية الخامة اللازمة لمنتج واحد
        public List<Product> Products { get; set; } = new List<Product>();
        public List<RawMaterial> RawMaterials { get; set; } = new List<RawMaterial>();
    }
}
