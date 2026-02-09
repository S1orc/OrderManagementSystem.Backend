using OrderManagementSystem.Data.Enums;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrderManagementSystem.Data.Entities
{
    public class Order
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [ForeignKey(nameof(Customer))] 
        public Guid CustomerId { get; set; }
        public virtual Customer Customer { get; set; } // Навигационное свойство

        [Required]
        public DateTime OrderDate { get; set; }

        public DateTime? ShipmentDate { get; set; }

        public int OrderNumber { get; set; }

        [Required]
        public OrderStatus Status { get; set; }

        // Коллекция элементов заказа (связь один-ко-многим)
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}