using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Products.Data;
using Products.Data.Models;
using Products.DTO;

namespace Products.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly AppDbContext _db;

        public CategoryController(AppDbContext db)
        {
            _db = db;
        }

        // GET: api/category
        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _db.Categories
                .Include(c => c.Products)  // جلب المنتجات المرتبطة
                .ToListAsync();
            return Ok(categories);
        }

        // GET: api/category/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var category = await _db.Categories
                .Include(c => c.Products)
                .SingleOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return NotFound($"Category Id {id} does not exist!");

            return Ok(category);
        }

        // POST: api/category
        [HttpPost]
        public async Task<IActionResult> AddCategory([FromBody] CategoryCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest("Category name is required.");

            var category = new Category
            {
                Name = dto.Name,
                Description = dto.Description
            };

            await _db.Categories.AddAsync(category);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCategoryById), new { id = category.Id }, category);
        }

        // PUT: api/category
        [HttpPut]
        public async Task<IActionResult> UpdateCategory([FromBody] Category category)
        {
            var existingCategory = await _db.Categories.SingleOrDefaultAsync(c => c.Id == category.Id);

            if (existingCategory == null)
                return NotFound($"Category Id {category.Id} does not exist!");

            if (string.IsNullOrWhiteSpace(category.Name))
                return BadRequest("Category name is required.");

            existingCategory.Name = category.Name;
            existingCategory.Description = category.Description;

            await _db.SaveChangesAsync();
            return Ok(existingCategory);
        }

        // DELETE: api/category/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveCategory(int id)
        {
            var category = await _db.Categories
                .Include(c => c.Products)
                .SingleOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return NotFound($"Category Id {id} does not exist!");

            if (category.Products.Any())
                return BadRequest("Cannot delete category with products. Remove products first.");

            _db.Categories.Remove(category);
            await _db.SaveChangesAsync();

            return Ok(category);
        }
    }
}
