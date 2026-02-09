using System.ComponentModel.DataAnnotations;

namespace OrderManagementSystem.Data.Entities
{
    public class Customer
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required, MaxLength(255)]
        public string Name { get; set; }

        [Required]
        [RegularExpression(@"^\d{4}-\d{4}$")]
        public string Code { get; set; }

        public string? Address { get; set; }

        [Range(0, 100)]
        public decimal? Discount { get; set; }

        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
