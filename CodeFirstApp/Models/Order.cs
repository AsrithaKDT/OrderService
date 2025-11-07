using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;



namespace CodeFirstApp.Models
    {
        public class Order
        {
            [Key]
            public int OrderId { get; set; }

            [Required, MaxLength(100)]
            public string? CustomerName { get; set; }

            public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        [Column(TypeName = "decimal(10,2)")] 
        [Range(0, double.MaxValue)]
        public decimal TotalAmount { get; set; }

        [MaxLength(50)]
            public string Status { get; set; } = "Pending";

            public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        }
    }

