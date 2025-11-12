using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ExpenseManagementAPI.Data;
using ExpenseManagementAPI.Models;

namespace ExpenseManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoriesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        
        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _context.Categories
                .Where(c => c.IsActive)
                .Select(c => new
                {
                    c.CategoryId,
                    c.Name,
                    c.Description
                })
                .ToListAsync();
                
            return Ok(categories);
        }
        
        [HttpPost]
        [Authorize(Roles = "Finance")]
        public async Task<IActionResult> CreateCategory([FromBody] CategoryDto dto)
        {
            var category = new Category
            {
                Name = dto.Name,
                Description = dto.Description,
                IsActive = true
            };
            
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            
            return CreatedAtAction(nameof(GetCategories), new { id = category.CategoryId }, new
            {
                category.CategoryId,
                category.Name,
                category.Description
            });
        }
        
        [HttpPut("{id}")]
        [Authorize(Roles = "Finance")]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] CategoryDto dto)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                return NotFound(new { message = "Category not found" });
                
            category.Name = dto.Name;
            category.Description = dto.Description;
            
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "Category updated successfully" });
        }
        
        [HttpDelete("{id}")]
        [Authorize(Roles = "Finance")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                return NotFound(new { message = "Category not found" });
                
            // Check if category is in use
            var inUse = await _context.Expenses.AnyAsync(e => e.CategoryId == id);
            if (inUse)
                return BadRequest(new { message = "Cannot delete category that is in use by expenses" });
                
            category.IsActive = false;
            await _context.SaveChangesAsync();
            
            return Ok(new { message = "Category deleted successfully" });
        }
    }
    
    public class CategoryDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
