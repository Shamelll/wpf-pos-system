using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PosSystem.Api.Data;
using PosSystem.Core.DTOs;
using PosSystem.Api.Entities;

namespace PosSystem.Api.Controllers
{
    [ApiController]
    [Route("/api/categories")]
    public class CategoriesController : ControllerBase
    {
        public CategoriesController(PosDbContext dbContext)
        {
            DbContext = dbContext;
        }
        private readonly PosDbContext DbContext;
        
        // Get all categories
        [HttpGet]
        public async Task<ActionResult<List<CategoryDto>>> GetCategories()
        {
            var categories = await DbContext.Categories.OrderBy(c => c.Name).Select(c => new CategoryDto(c.Id, c.Name)).ToListAsync();
            return Ok(categories);
        }



        // Create a category
        [HttpPost]
        public async Task<ActionResult<CategoryDto>> CreateCategory(CreateCategoryRequest request)
        {
            // 1. Validate: no empty names
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return BadRequest("Name is required.");
            }

            var name = request.Name.Trim();

            // 2. Check for duplicates (case-insensitive)
            bool exists = await DbContext.Categories.AnyAsync(c => c.Name.ToLower() == name.ToLower());

            if (exists)
            {
                return Conflict($"A category named '{name}' already exists.");
            }

            // 3. Create and save
            var category = new CategoryEntity { Name = name };
            DbContext.Categories.Add(category);
            await DbContext.SaveChangesAsync();   // the database assigns category.Id here

            // 4. Return 201 Created, with the new category
            var categoryDto = new CategoryDto(category.Id, name);
            return Created($"/api/categories/{category.Id}", categoryDto);
        }

        // Get category by id
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryDto>> GetCategoryById(int id)
        {
            var category = await DbContext.Categories.FindAsync(id);

            if (category == null)
            {
                return NotFound($"Category with id {id} not found");
            }

            var categoryDto = new CategoryDto(id, category.Name);
            return Ok(categoryDto);
        }

        // Get category by name
        [HttpGet("search")]
        public async Task<ActionResult<CategoryDto>> GetCategoryByName([FromQuery] string name)
        {
            var category = await DbContext.Categories.FirstOrDefaultAsync(c => c.Name.ToLower() == name.ToLower());

            if (category == null)
            {
                return NotFound("Category not found");
            }

            var categoryDto = new CategoryDto(category.Id, category.Name);
            return Ok(categoryDto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategoryById(int id)
        {

            var category = await DbContext.Categories.FindAsync(id);

            if (category == null)
            {
                return NotFound($"Category with id {id} cannot be deleted as it does not exist.");
            }

            bool notEmpty = await DbContext.Products.AnyAsync(p => p.CategoryId == id);

            if (notEmpty)
            {
                return Conflict($"Category with id {id} contains products!");
            }
            DbContext.Categories.Remove(category);
            await DbContext.SaveChangesAsync();

            return NoContent();
        }


    }
}
