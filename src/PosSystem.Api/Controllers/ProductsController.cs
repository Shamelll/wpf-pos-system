using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PosSystem.Api.Data;
using PosSystem.Api.Entities;
using PosSystem.Core.DTOs;

namespace PosSystem.Api.Controllers
{
    [ApiController]
    [Route("/api/products")]
    public class ProductsController : ControllerBase
    {
        public ProductsController(PosDbContext dbContext) 
        { 
            DbContext = dbContext;
        }
        private readonly PosDbContext DbContext;

        // Get all products
        [HttpGet]
        public async Task<ActionResult<List<ProductDto>>> GetProducts()
        {
            var products = await DbContext.Products.OrderBy(p => p.Name).Select(p => new ProductDto(p.Id, p.Name, p.Category.Name, p.Price, p.Quantity)).ToListAsync();
            return Ok(products);
        }

        // Create a new product
        [HttpPost]
        public async Task<ActionResult<ProductDto>> CreateProduct(CreateProductRequest request)
        {
            // No empty names
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return BadRequest("Name is required.");
            }

            // No negative numbers
            var name = request.Name.Trim();
            if (request.Price < 0 || request.Quantity <0)
            {
                return BadRequest("Price or quantity cannot be negative numbers.");
            }

            // Make sure the category the product is being added to exists
            var category = await DbContext.Categories.FindAsync(request.CategoryId);
            if (category == null)
            {
                return NotFound($"A category with the id '{request.CategoryId}' does not exist.");
            }

            // Check if name is taken by another product
            var findDupe = await DbContext.Products.FirstOrDefaultAsync(p => p.Name.ToLower() == name.ToLower());
            if (findDupe != null)
            {
                return Conflict($"Product with id {findDupe.Id} already has the name {name}!");
            }

            // Create and save
            var product = new ProductEntity { Name = name, Price =  request.Price, Quantity = request.Quantity, CategoryId = request.CategoryId };
            DbContext.Products.Add(product);
            await DbContext.SaveChangesAsync();   // the database assigns product.Id here

            // Return 201 Created, with the new product
            var dto = new ProductDto(product.Id, product.Name, category.Name, product.Price, product.Quantity);
            return Created($"/api/products/{product.Id}", dto);

        }

        // Get a product by ID
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProductById(int id)
        {
            var productDto = await DbContext.Products
                .Where(p => p.Id == id)
                .Select(p => new ProductDto(p.Id, p.Name, p.Category.Name, p.Price, p.Quantity))
                .FirstOrDefaultAsync();

            if (productDto == null)
            {
                return NotFound($"Product with id {id} not found");
            }

            return Ok(productDto);
        }

        // Update a product
        [HttpPut("{id}")]
        public async Task<ActionResult<ProductDto>> UpdateProduct(int id, UpdateProductRequest request)
        {
            // If no name
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return BadRequest("Name is required.");
            }
            // If negative price
            if (request.Price < 0)
            {
                return BadRequest("Price cannot be negative.");
            }

            var name = request.Name.Trim();
            // If no product with id
            var product = await DbContext.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound($"Product with id {id} cannot be updated as it does not exist.");
            }

            // If category not found
            var category = await DbContext.Categories.FindAsync(request.CategoryId);
            if (category == null)
            {
                return NotFound($"Category with id {request.CategoryId} cannot be found.");
            }

            // Name must be unique to avoid products having the same name
            bool nameTaken = await DbContext.Products.AnyAsync(p => p.Id != id && p.Name.ToLower() == name.ToLower());
            if (nameTaken)
            {
                return Conflict($"The name {request.Name} is already taken!");
            }

            product.Name = name;
            product.Price = request.Price;
            product.CategoryId = request.CategoryId;

            await DbContext.SaveChangesAsync();

            var productDto = new ProductDto(id, name, category.Name, request.Price, product.Quantity);
            return Ok(productDto);
        }


        // Update stock of a product by id by increasing rather than replacing
        [HttpPost("{id}/stock")]
        public async Task<ActionResult<ProductDto>> UpdateStock(int id,AddStockRequest request)
        {

            var product = await DbContext.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound($"Product with id {id} cannot be updated as it does not exist.");
            }
            if (request.Amount <= 0)
            {
                return BadRequest("Amount must be greater than zero!");
            }

            product.Quantity = product.Quantity + request.Amount;

            await DbContext.SaveChangesAsync();

            var productDto = await DbContext.Products
                .Where(p => p.Id == id)
                .Select(p => new ProductDto(p.Id, p.Name, p.Category.Name, p.Price, p.Quantity))
                .FirstOrDefaultAsync();
            return Ok(productDto);
        }

        // Delete a product by ID
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProductById(int id)
        {
            var product = await DbContext.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound($"Product with id {id} cannot be deleted as it does not exist");
            }
            
            DbContext.Products.Remove(product);
            await DbContext.SaveChangesAsync();
            return NoContent();
        }


    }
}
