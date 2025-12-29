using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdminDashboard_UI.Models
{
    [Table("Products")]
    public class Products
    {
        [Key]
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; } = 0.0M;
        public string? Color { get; set; }

        // 🔥 NEW: OWNER OF THIS PRODUCT
        // This tells which user created this product
        public int UserId { get; set; }
    }
}
