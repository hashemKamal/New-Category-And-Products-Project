using Microsoft.AspNetCore.Mvc;
using Products.Data.Models;
using Products.DTO;
namespace IProducts.Controllers
{
    public interface IProductsController
    {
        Task<IActionResult> GetProducts();
        Task<IActionResult> GetProductById(int id);
        Task<IActionResult> AddProduct(ProductCreateDto productDto);
        Task<IActionResult> UpdateProduct(ProductUpdateDto productDto);
        Task<IActionResult> RemoveProduct(int id);
    }
}
