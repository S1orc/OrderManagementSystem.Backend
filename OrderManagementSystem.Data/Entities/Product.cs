using System.ComponentModel.DataAnnotations;

namespace OrderManagementSystem.Data.Entities
{
    public class Product
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [RegularExpression(@"^\d{2}-\d{4}-[A-Z]{2}\d{2}$")]
        public string Code { get; set; }

        [Required, MaxLength(255)]
        public string Name { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        [MaxLength(30)]
        public string? Category { get; set; }

        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}