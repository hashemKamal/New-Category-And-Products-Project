//using System;
//using IProducts.Controllers;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Data.SqlClient;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Logging;
//using Products.Data;
//using Products.Data.Models;
//using Products.DTO;

//namespace Products.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class ProductsController : ControllerBase , IProductsController
//    {

//        public ProductsController(AppDbContext db, ILogger<ProductsController> logger)
//        {
//            _db = db;
//            _logger = logger;
//        }
//        private readonly AppDbContext _db;
//        private readonly ILogger<ProductsController> _logger;

//        [HttpGet]
//        public async Task<IActionResult> GetProducts()
//        {
//            var p = await _db.Products
//                .Include(p => p.Category)
//                .ToListAsync();

//            return Ok(p);
//        }

//        [HttpGet("{id}")]
//        public async Task<IActionResult> GetProductById(int id)
//        {
//            var p = await _db.Products
//                .Include(p => p.Category)
//                .SingleOrDefaultAsync(p => p.Id == id);

//            if (p == null)
//                return NotFound($"Product Id {id} Not Exist!");

//            return Ok(p);
//        }
//        [HttpPost]
//        public async Task<IActionResult> AddProduct([FromBody] ProductCreateDto dto)
//        {
//            // log connection+database to ensure app is pointing to the DB you inspect
//            try
//            {
//                var conn = _db.Database.GetDbConnection();
//                _logger.LogDebug("AddProduct invoked. ConnectionString={Conn}, Database={Db}, DataSource={Ds}",
//                    conn?.ConnectionString, conn?.Database, conn?.DataSource);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogWarning(ex, "Failed to read DbConnection info");
//            }

//            _logger.LogDebug("Checking Category existence for Id={CategoryId}", dto.CategoryId);
//            var categoryExists = await _db.Categories.AnyAsync(c => c.Id == dto.CategoryId);
//            _logger.LogDebug("CategoryId {CategoryId} exists={Exists}", dto.CategoryId, categoryExists);

//            if (!categoryExists)
//                return BadRequest($"CategoryId {dto.CategoryId} does not exist!");

//            var product = new Product
//            {
//                Name = dto.Name,
//                Description = dto.Description,
//                Price = dto.Price,
//                StockQuantity = dto.StockQuantity,
//                CategoryId = dto.CategoryId
//            };

//            await _db.Products.AddAsync(product);

//            try
//            {
//                _logger.LogDebug("Saving product (CategoryId={CategoryId})", dto.CategoryId);
//                await _db.SaveChangesAsync();
//            }
//            catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx && sqlEx.Number == 547)
//            {
//                // FK violation (SQL Server error number 547)
//                _logger.LogError(ex, "Foreign key violation when saving product for CategoryId {CategoryId}. Sql.Number={SqlNumber}", dto.CategoryId, sqlEx.Number);
//                return BadRequest($"Invalid CategoryId {dto.CategoryId}: database foreign key constraint violated. Details: {sqlEx.Message}");
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Unexpected error when saving product for CategoryId {CategoryId}", dto.CategoryId);
//                throw;
//            }

//            return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, product);
//        }



//        //public async Task<IActionResult> UpdateProduct([FromBody] ProductDto productDto)
//        //...
//        [HttpDelete("{id}")]
//               public async Task<IActionResult> RemoveProduct(int id)
//              {
//                  var p = await _db.Products.SingleOrDefaultAsync(p => p.Id == id);
//                   if (p == null)
//                   {
//                        return NotFound($"Product Id {id} Not Exist! ");
//                   }
//                    _db.Products.Remove(p);
//                    // delete product where id = 5
//                    _db.SaveChanges();
//                    return Ok(p);
//                }

//        [HttpPut]

//        public async Task<IActionResult> UpdateProduct(ProductUpdateDto productDto)
//        {
//            var existingProduct = await _db.Products.SingleOrDefaultAsync(p => p.Id == productDto.Id);
//            if (existingProduct == null)
//                return NotFound($"Product Id {productDto.Id} does not exist!");

//            var categoryExists = await _db.Categories.AnyAsync(c => c.Id == productDto.CategoryId);
//            if (!categoryExists)
//                return BadRequest($"CategoryId {productDto.CategoryId} does not exist!");

//            existingProduct.Name = productDto.Name;
//            existingProduct.Description = productDto.Description;
//            existingProduct.Price = productDto.Price;
//            existingProduct.StockQuantity = productDto.StockQuantity;
//            existingProduct.CategoryId = productDto.CategoryId;

//            await _db.SaveChangesAsync();

//            return Ok(existingProduct);
//        }
//    }
//}
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using Products.Data;
//using Products.Data.Models;
//using Products.Data.DTOs;

//namespace Products.Api.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class ProductsController : ControllerBase
//    {
//        private readonly AppDbContext _db;

//        public ProductsController(AppDbContext db)
//        {
//            _db = db;
//        }

//        // GET api/products
//        [HttpGet]
//        public ActionResult<IEnumerable<ProductDto>> Get()
//        {
//            var products = _db.Products
//                .Include(p => p.Category)
//                .Select(p => new ProductDto
//                {
//                    Id = p.Id,
//                    Name = p.Name,
//                    Description = p.Description,
//                    Price = p.Price,
//                    StockQuantity = p.StockQuantity,
//                    CategoryName = p.Category!.Name
//                })
//                .ToList();

//            return Ok(products);
//        }

//        // POST api/products
//        [HttpPost]
//        public ActionResult<ProductDto> Create(ProductCreateDto dto)
//        {
//            var category = _db.Categories.Find(dto.CategoryId);
//            if (category == null)
//                return BadRequest("Invalid CategoryId");

//            var product = new Product
//            {
//                Name = dto.Name,
//                Description = dto.Description,
//                Price = dto.Price,
//                StockQuantity = dto.StockQuantity,
//                CategoryId = dto.CategoryId
//            };

//            _db.Products.Add(product);
//            _db.SaveChanges();

//            var result = new ProductDto
//            {
//                Id = product.Id,
//                Name = product.Name,
//                Description = product.Description,
//                Price = product.Price,
//                StockQuantity = product.StockQuantity,
//                CategoryName = category.Name
//            };

//            return CreatedAtAction(nameof(Get), new { id = product.Id }, result);
//        }

//        // PUT api/products/{id}
//        [HttpPut("{id}")]
//        public ActionResult<ProductDto> Update(int id, ProductUpdateDto dto)
//        {
//            var product = _db.Products.Include(p => p.Category).FirstOrDefault(p => p.Id == id);
//            if (product == null)
//                return NotFound("Product not found");

//            var category = _db.Categories.Find(dto.CategoryId);
//            if (category == null)
//                return BadRequest("Invalid CategoryId");

//            // تحديث القيم
//            product.Name = dto.Name;
//            product.Description = dto.Description;
//            product.Price = dto.Price;
//            product.StockQuantity = dto.StockQuantity;
//            product.CategoryId = dto.CategoryId;

//            _db.SaveChanges();

//            var result = new ProductDto
//            {
//                Id = product.Id,
//                Name = product.Name,
//                Description = product.Description,
//                Price = product.Price,
//                StockQuantity = product.StockQuantity,
//                CategoryName = category.Name
//            };

//            return Ok(result);
//        }


//        // DELETE api/products/{id}
//        [HttpDelete("{id}")]
//        public IActionResult Delete(int id)
//        {
//            var product = _db.Products.Find(id);
//            if (product == null)
//                return NotFound("Product not found");

//            _db.Products.Remove(product);
//            _db.SaveChanges();

//            return NoContent(); // 204
//        }

//    }
//}



using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Products.Data;
using Products.Data.Models;
using Products.Data.DTOs;

namespace Products.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ProductsController(AppDbContext db)
        {
            _db = db;
        }

        // GET api/products
        [HttpGet]
        public ActionResult<IEnumerable<ProductDto>> Get()
        {
            var products = _db.Products
                .Include(p => p.Category)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    StockQuantity = p.StockQuantity,
                    CategoryName = p.Category!.Name
                })
                .ToList();

            return Ok(products);
        }

        // GET api/products/{id}
        [HttpGet("{id}")]
        public ActionResult<ProductDto> GetById(int id)
        {
            var product = _db.Products
                .Include(p => p.Category)
                .Where(p => p.Id == id)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    StockQuantity = p.StockQuantity,
                    CategoryName = p.Category!.Name
                })
                .FirstOrDefault();

            if (product == null)
                return NotFound("Product not found");

            return Ok(product);
        }

        // POST api/products
        [HttpPost]
        public ActionResult<ProductDto> Create(ProductCreateDto dto)
        {
            var category = _db.Categories.Find(dto.CategoryId);
            if (category == null)
                return BadRequest("Invalid CategoryId");

            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                StockQuantity = dto.StockQuantity,
                CategoryId = dto.CategoryId
            };

            _db.Products.Add(product);
            _db.SaveChanges();

            var result = new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                CategoryName = category.Name
            };

            return CreatedAtAction(nameof(GetById), new { id = product.Id }, result);
        }

        // PUT api/products/{id}
        [HttpPut("{id}")]
        public ActionResult<ProductDto> Update(int id, ProductUpdateDto dto)
        {
            var product = _db.Products.Include(p => p.Category).FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound("Product not found");

            var category = _db.Categories.Find(dto.CategoryId);
            if (category == null)
                return BadRequest("Invalid CategoryId");

            // تحديث القيم
            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.StockQuantity = dto.StockQuantity;
            product.CategoryId = dto.CategoryId;

            _db.SaveChanges();

            var result = new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                CategoryName = category.Name
            };

            return Ok(result);
        }

        // DELETE api/products/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var product = _db.Products.Find(id);
            if (product == null)
                return NotFound("Product not found");

            _db.Products.Remove(product);
            _db.SaveChanges();

            return NoContent();
        }

       
    }
}
