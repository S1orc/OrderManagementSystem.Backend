using OrderManagementSystem.Data.Enums;

namespace OrderManagementSystem.Business.Dtos
{
    public class OrderDto
    {
        public Guid Id { get; set; }
        public int OrderNumber { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? ShipmentDate { get; set; }
        public OrderStatus Status { get; set; }

        public CustomerSimpleDto Customer { get; set; }
        public List<OrderItemDto> Items { get; set; } = new();
        public decimal TotalAmount => Items.Sum(i => i.ItemsCount * i.ItemPrice);
    }

    public class CreateOrderDto
    {
        public List<CreateOrderItemDto> Items { get; set; } = new();
    }

    public class CreateOrderByManagerDto
    {
        public Guid CustomerId { get; set; }
        public List<CreateOrderItemDto> Items { get; set; } = new();
    }


    public class UpdateOrderStatusDto
    {
        public OrderStatus Status { get; set; }
        public DateTime? ShipmentDate { get; set; }
    }

    // Вспомогательные DTO
    public class OrderSimpleDto
    {
        public Guid Id { get; set; }
        public int OrderNumber { get; set; }
        public DateTime OrderDate { get; set; }
        public OrderStatus Status { get; set; }
    }

    public class CustomerSimpleDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
    }
}