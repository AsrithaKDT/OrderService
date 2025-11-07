using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CodeFirstApp.Models
{
    public class OrderItem
    {
        [Key]
        public int OrderItemId { get; set; }

        public int OrderId { get; set; }

        [Required, MaxLength(100)]
        public string ProductName { get; set; } = string.Empty; // ✅ fixed

        public int Quantity { get; set; }

        public decimal Price { get; set; }

        [JsonIgnore] 
        public Order? Order { get; set; }
    }
}
