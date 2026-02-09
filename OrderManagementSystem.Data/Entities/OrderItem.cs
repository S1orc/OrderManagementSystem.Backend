using System.ComponentModel.DataAnnotations;

namespace OrderManagementSystem.Data.Entities
{
    public class OrderItem
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid OrderId { get; set; }

        [Required]
        public Guid ProductId { get; set; }

        [Required, Range(1, int.MaxValue)]
        public int ItemsCount { get; set; }

        [Required, Range(0, double.MaxValue)]
        public decimal ItemPrice { get; set; }

        // Навигационные свойства
        public virtual Order Order { get; set; }
        public virtual Product Product { get; set; }
    }
}