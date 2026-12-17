using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PosSystem.Api.Data;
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

        [HttpGet]
        public async Task<ActionResult<List<CategoryEntity>>> GetCategories()
        {
            var categories = await DbContext.Categories.OrderBy(c => c.Name).ToListAsync();
            return categories;
        }

        [HttpPost]
        public async Task<ActionResult<CategoryEntity>> CreateCategory(CreateCategoryRequest request)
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
            return Created($"/api/categories/{category.Id}", category);
        }
        public record CreateCategoryRequest(string Name);

        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryEntity>> GetCategoryById(int id)
        {
            var category = await DbContext.Categories.FindAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            return Ok(category);
        }

        [HttpGet("search")]
        public async Task<ActionResult<CategoryEntity>> GetCategoryByName([FromQuery] string name)
        {
            var category = await DbContext.Categories.FirstOrDefaultAsync(c => c.Name.ToLower() == name.ToLower());

            if (category == null)
            {
                return NotFound("Category not found");
            }

            return Ok(category);
        }
    }
}
