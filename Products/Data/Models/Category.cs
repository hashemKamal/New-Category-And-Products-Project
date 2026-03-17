//using System.Collections.Generic;
//using System.ComponentModel.DataAnnotations;

//namespace Products.Data.Models
//{
//    public class Category
//    {
//        [Key]
//        public int Id { get; set; }

//        [Required, MaxLength(100)]
//        public string Name { get; set; } = string.Empty;

//        public ICollection<Product> Products { get; set; } = new List<Product>();
//    }
//}
//using System.ComponentModel.DataAnnotations;
//using System.Text.Json.Serialization;

//namespace Products.Data.Models
//{
//    public class Category
//    {
//        [Key]
//        public int Id { get; set; }

//        [Required, MaxLength(100)]
//        public string Name { get; set; } = string.Empty;

//        // Prevent JSON loop
//        [JsonIgnore]
//        public ICollection<Product>? Products { get; set; }
//    }
//}

using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Products.Data.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        //?
        [JsonIgnore] //   circular reference
        public ICollection<Product>? Products { get; set; }
    }
}
