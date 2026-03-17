using Microsoft.AspNetCore.Mvc;
using Products.Data.DTOs;
using Products.Data.Models;

namespace IProducts.Controllers
{
    public interface IProductsController
    {
        Task<IActionResult> AddProduct(ProductCreateDto productCreateDto);
        Task<IActionResult> GetProducts();
        Task<IActionResult> GetProductById(int id);
        Task<IActionResult> UpdateProduct(ProductUpdateDto productUpdateDto);
        Task<IActionResult> RemoveProduct(int id);
    }
}
