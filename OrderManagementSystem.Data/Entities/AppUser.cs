using System.ComponentModel.DataAnnotations;
using OrderManagementSystem.Data.Enums;

namespace OrderManagementSystem.Data.Entities
{
    public class AppUser
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required, MaxLength(100)]
        public string UserName { get; set; }

        [Required, MaxLength(255)]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required, MaxLength(50)]
        public UserRole Role { get; set; }

        public Guid? CustomerId { get; set; } // null для менеджера

        public virtual Customer Customer { get; set; }
    }
}
