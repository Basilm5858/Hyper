using System.ComponentModel.DataAnnotations;

namespace Hyper.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Role { get; set; }
        [Required]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "Phone number must be exactly 11 digits.")]
        public string Phone { get; set; }
        [Required]
        public string fingerprint_number { get; set; }
    }
}
