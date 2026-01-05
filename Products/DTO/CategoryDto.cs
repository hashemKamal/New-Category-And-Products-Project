namespace Products.Data.DTOs
{
    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int ProductCount { get; set; } // عدد المنتجات المرتبطة
    }
}
