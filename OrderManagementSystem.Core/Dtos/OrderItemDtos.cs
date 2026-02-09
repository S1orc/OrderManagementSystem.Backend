namespace OrderManagementSystem.Business.Dtos
{
    public class OrderItemDto
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int ItemsCount { get; set; }
        public decimal ItemPrice { get; set; }
        public decimal Total => ItemsCount * ItemPrice;
    }

    public class CreateOrderItemDto
    {
        public Guid ProductId { get; set; }
        public int ItemsCount { get; set; }
    }
}