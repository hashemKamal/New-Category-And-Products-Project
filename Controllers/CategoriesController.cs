using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Products.Data;
using Products.Data.Models;
using Products.Data.DTOs;

namespace Products.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _db;

        public CategoriesController(AppDbContext db)
        {
            _db = db;
        }

        // GET api/categories
        [HttpGet]
        public ActionResult<IEnumerable<CategoryDto>> Get()
        {
            var categories = _db.Categories
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    ProductCount = c.Products!.Count
                })
                .ToList();

            return Ok(categories);
        }

        // GET api/categories/{id}
        [HttpGet("{id}")]
        public ActionResult<CategoryDto> GetById(int id)
        {
            var category = _db.Categories
                .Where(c => c.Id == id)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    ProductCount = c.Products!.Count
                })
                .FirstOrDefault();

            if (category == null)
                return NotFound("Category not found");

            return Ok(category);
        }

        // POST api/categories
        [HttpPost]
        public ActionResult<CategoryDto> Create(CategoryCreateDto dto)
        {
            var category = new Category
            {
                Name = dto.Name
            };

            _db.Categories.Add(category);
            _db.SaveChanges();

            var result = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                ProductCount = 0
            };

            return CreatedAtAction(nameof(GetById), new { id = category.Id }, result);
        }

        // PUT api/categories/{id}
        [HttpPut("{id}")]
        public ActionResult<CategoryDto> Update(int id, CategoryUpdateDto dto)
        {
            var category = _db.Categories.Find(id);
            if (category == null)
                return NotFound("Category not found");

            category.Name = dto.Name;
            _db.SaveChanges();

            var result = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                ProductCount = category.Products?.Count ?? 0
            };

            return Ok(result);
        }

        // DELETE api/categories/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var category = _db.Categories
                .Include(c => c.Products)
                .FirstOrDefault(c => c.Id == id);

            if (category == null)
                return NotFound("Category not found");

            if (category.Products != null && category.Products.Any())
                return BadRequest("Cannot delete category with products");

            _db.Categories.Remove(category);
            _db.SaveChanges();

            return NoContent();
        }

       
    }
}
