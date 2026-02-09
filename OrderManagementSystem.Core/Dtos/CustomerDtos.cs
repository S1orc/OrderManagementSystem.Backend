namespace OrderManagementSystem.Business.Dtos
{
    public class CustomerDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; } // Формат "XXXX-ГГГГ"
        public string? Address { get; set; }
        public decimal? Discount { get; set; }
    }

    public class CreateCustomerDto
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string? Address { get; set; }
        public decimal? Discount { get; set; }
    }

    public class CustomerWithOrdersDto : CustomerDto
    {
        public List<OrderSimpleDto> Orders { get; set; } = new();
    }
}