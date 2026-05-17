using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Hyper.Models
{
    public class ProductMaterial
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        public int RawMaterialId { get; set; }

        [Required]
        public decimal QuantityRequired { get; set; }  // كمية الخامة اللازمة لمنتج واحد

        // Navigation
        [ForeignKey("ProductId")]
        public Product Product { get; set; }

        [ForeignKey("RawMaterialId")]
        public RawMaterial RawMaterial { get; set; }
    }
}
