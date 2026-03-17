//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;

//namespace Products.Data.Models
//{
//    public class Product
//    {
//        [Key]
//        public int Id { get; set; }

//        [Required, MaxLength(100)]
//        public string Name { get; set; } = string.Empty;

//        // optional description
//        public string? Description { get; set; } = null;

//        [Required]
//        public decimal Price { get; set; }

//        [Required]
//        public int StockQuantity { get; set; }

//        // Foreign key to Category
//        [Required]
//        public int CategoryId { get; set; }

//        // navigation property
//        public Category? Category { get; set; }
//    }
//}
using System.ComponentModel.DataAnnotations;

namespace Products.Data.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public int StockQuantity { get; set; }

        // Foreign key
        [Required]
        public int CategoryId { get; set; }

        // navigation
        public Category? Category { get; set; }
    }
}
