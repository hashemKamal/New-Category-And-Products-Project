//namespace Products.DTO
//{
//    public class ProductUpdateDto
//    {
//        public int Id { get; set; }
//        public string Name { get; set; } = null!;
//        public string? Description { get; set; }
//        public decimal Price { get; set; }
//        public int StockQuantity { get; set; }
//        public int CategoryId { get; set; }
//    }
//}
namespace Products.Data.DTOs
{
    public class ProductUpdateDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
    }
}
