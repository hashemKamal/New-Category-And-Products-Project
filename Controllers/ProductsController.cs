using IProducts.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Products.Data;
using Products.Data.Models;
using Products.DTO;

namespace Products.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase , IProductsController
    {

        public ProductsController(AppDbContext db)
        {
            _db = db;
        }
        private readonly AppDbContext _db;

        //        [HttpGet]
        //        public async Task<IActionResult> GetProducts()
        //        {
        //            var p = await _db.Products.ToListAsync();
        //            return Ok(p);
        //        }

        //        [HttpGet("{id}")]
        //        public async Task<IActionResult> GetProductById(int id)
        //        {

        //            var p = await _db.Products.SingleOrDefaultAsync(p => p.Id == id);
        //            //var p = await _db.Products.Where(p => p.Id == id).FirstAsync();
        //            // select * from product where id = 5
        //            // lamda expression
        //            //var p =  _db.Products.ToList().Where(item => item.Id == id).First();
        //            // select * from product
        //            if (p == null)
        //            {
        //                return NotFound($"Product Id {id} Not Exist! ");
        //            }


        //            return Ok(p);
        //        }

        //        [HttpPost]
        //        public async Task<IActionResult> AddProduct([FromBody] Product product)
        //        {
        //            // 1 — تأكد إن الـ CategoryId موجود في جدول Category
        //            var categoryExists = await _db.Categories.AnyAsync(c => c.Id == product.CategoryId);

        //            if (!categoryExists)
        //            {
        //                return BadRequest($"CategoryId {product.CategoryId} does not exist!");
        //            }

        //            // 2 — إضافة المنتج
        //            await _db.Products.AddAsync(product);
        //            await _db.SaveChangesAsync();

        //            return Ok(product);
        //        }


        //        [HttpDelete("{id}")]
        //        public async Task<IActionResult> RemoveProduct(int id)
        //        {
        //            var p = await _db.Products.SingleOrDefaultAsync(p => p.Id == id);
        //            if (p == null)
        //            {
        //                return NotFound($"Product Id {id} Not Exist! ");
        //            }
        //            _db.Products.Remove(p);
        //            // delete product where id = 5
        //            _db.SaveChanges();
        //            return Ok(p);
        //        }


        //        [HttpPut]
        //        public async Task<IActionResult> UpdateProduct([FromBody] Product product)
        //        {
        //            // 1 — نتأكد المنتج موجود
        //            var existingProduct = await _db.Products.SingleOrDefaultAsync(p => p.Id == product.Id);

        //            if (existingProduct == null)
        //            {
        //                return NotFound($"Product Id {product.Id} does not exist!");
        //            }

        //            // 2 — نتأكد الـ CategoryId موجود
        //            var categoryExists = await _db.Categories.AnyAsync(c => c.Id == product.CategoryId);

        //            if (!categoryExists)
        //            {
        //                return BadRequest($"CategoryId {product.CategoryId} does not exist!");
        //            }

        //            // 3 — نحدث البيانات
        //            existingProduct.Name = product.Name;
        //            existingProduct.Description = product.Description;
        //            existingProduct.Price = product.Price;
        //            existingProduct.StockQuantity = product.StockQuantity;
        //            existingProduct.CategoryId = product.CategoryId;
        //            existingProduct.Image = product.Image;

        //            await _db.SaveChangesAsync();

        //            return Ok(existingProduct);
        //        }

        //    }
        //}

        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var p = await _db.Products
                .Include(p => p.Category)
                .ToListAsync();

            return Ok(p);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var p = await _db.Products
                .Include(p => p.Category)
                .SingleOrDefaultAsync(p => p.Id == id);

            if (p == null)
                return NotFound($"Product Id {id} Not Exist!");

            return Ok(p);
        }
        [HttpPost]
        public async Task<IActionResult> AddProduct([FromBody] ProductCreateDto dto)
        {
            if (!await _db.Categories.AnyAsync(c => c.Id == dto.CategoryId))
                return BadRequest($"CategoryId {dto.CategoryId} does not exist!");

            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                StockQuantity = dto.StockQuantity,
                CategoryId = dto.CategoryId
            };

            await _db.Products.AddAsync(product);

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException sqlEx && sqlEx.Number == 547)
            {
                // FK violation (SQL Server error number 547)
                return BadRequest($"Invalid CategoryId {dto.CategoryId}: database foreign key constraint violated. Details: {sqlEx.Message}");
            }

            return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, product);
        }



        //public async Task<IActionResult> UpdateProduct([FromBody] ProductDto productDto)
        //{
        //    var existingProduct = await _db.Products.SingleOrDefaultAsync(p => p.Id == productDto.Id);
        //    if (existingProduct == null)
        //        return NotFound($"Product Id {productDto.Id} does not exist!");

        //    var categoryExists = await _db.Categories.AnyAsync(c => c.Id == productDto.CategoryId);
        //    if (!categoryExists)
        //        return BadRequest($"CategoryId {productDto.CategoryId} does not exist!");

        //    existingProduct.Name = productDto.Name;
        //    existingProduct.Description = productDto.Description;
        //    existingProduct.Price = productDto.Price;
        //    existingProduct.StockQuantity = productDto.StockQuantity;
        //    existingProduct.CategoryId = productDto.CategoryId;

        //    await _db.SaveChangesAsync();

        //    return Ok(existingProduct);
        //}

        [HttpDelete("{id}")]
               public async Task<IActionResult> RemoveProduct(int id)
              {
                  var p = await _db.Products.SingleOrDefaultAsync(p => p.Id == id);
                   if (p == null)
                   {
                        return NotFound($"Product Id {id} Not Exist! ");
                   }
                    _db.Products.Remove(p);
                    // delete product where id = 5
                    _db.SaveChanges();
                    return Ok(p);
                }

        [HttpPut]

        public async Task<IActionResult> UpdateProduct(ProductUpdateDto productDto)
        {
            var existingProduct = await _db.Products.SingleOrDefaultAsync(p => p.Id == productDto.Id);
            if (existingProduct == null)
                return NotFound($"Product Id {productDto.Id} does not exist!");

            var categoryExists = await _db.Categories.AnyAsync(c => c.Id == productDto.CategoryId);
            if (!categoryExists)
                return BadRequest($"CategoryId {productDto.CategoryId} does not exist!");

            existingProduct.Name = productDto.Name;
            existingProduct.Description = productDto.Description;
            existingProduct.Price = productDto.Price;
            existingProduct.StockQuantity = productDto.StockQuantity;
            existingProduct.CategoryId = productDto.CategoryId;

            await _db.SaveChangesAsync();

            return Ok(existingProduct);
        }
    }
}
