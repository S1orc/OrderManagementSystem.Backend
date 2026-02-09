namespace OrderManagementSystem.Business.Dtos
{
    public class ProductDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; } // Формат "XX-XXXX-YYXX"
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }
    }

    public class CreateProductDto // Для создания (без Id)
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }
    }
}