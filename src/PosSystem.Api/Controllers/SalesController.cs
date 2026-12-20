using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PosSystem.Api.Data;
using PosSystem.Api.Entities;
using PosSystem.Core.DTOs;


namespace PosSystem.Api.Controllers
{
    [ApiController]
    [Route("/api/sales")]
    public class SalesController : ControllerBase
    {
        public SalesController(PosDbContext dbContext)
        {
            DbContext = dbContext;
        }
        private readonly PosDbContext DbContext;
        private const decimal TaxRate = 0.13m;
        
        // Get all sales
        [HttpGet]
        public async Task<ActionResult<List<SaleDto>>> GetSales([FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var query = DbContext.Sales.AsQueryable();

            if (from.HasValue)
            {
                query = query.Where(s => s.Date >= from.Value.Date);
            }

            if (to.HasValue)
            {
                var endExclusive = to.Value.Date.AddDays(1);
                query = query.Where(s => s.Date < endExclusive);
            }

            var sales = await query
                .OrderByDescending(s => s.Date)
                .Select(s => new SaleDto(
                    s.Id,
                    s.Date,
                    s.Items.Select(i => new SaleItemDto(        // convert each item too
                        i.ProductId,
                        i.ProductName,
                        i.Category,
                        i.UnitPrice,
                        i.Quantity,
                        i.UnitPrice * i.Quantity)).ToList(),    // LineTotal is calculated here
                    s.SubTotal,
                    s.Tax,
                    s.Total))
                .ToListAsync();
            return Ok(sales);
        }

        // Get sale by id
        [HttpGet("{id}")]
        public async Task<ActionResult<SaleDto>> GetSaleById(int id){

            var saleDto = await DbContext.Sales.Where(s => s.Id == id).Select(s => new SaleDto(
                id,
                s.Date,
                s.Items.Select(i => new SaleItemDto(        // convert each item too
                            i.ProductId,
                            i.ProductName,
                            i.Category,
                            i.UnitPrice,
                            i.Quantity,
                            i.UnitPrice * i.Quantity)).ToList(),
                s.SubTotal,
                s.Tax, s.Total)).FirstOrDefaultAsync();
            if (saleDto == null)
            {
                return NotFound($"Sale with id {id} could not be found");
            }

            return Ok(saleDto);
        }

        // Check out endpoint. Finalize a sale
        [HttpPost]
        public async Task<ActionResult<SaleDto>> CreateSale(CreateSaleRequest request)
        {
            // Validate the request itself
            if (request.Items == null || request.Items.Count == 0)
            {
                return BadRequest("The cart is empty.");
            }
            if (request.Items.Any(i => i.Quantity <= 0))
            {
                return BadRequest("Every quantity must be greater than zero.");
            }

            var productIds = request.Items.Select(i => i.ProductId).ToList();
            if (productIds.Distinct().Count() != productIds.Count)
            {
                return BadRequest("Each product can only appear once in the cart.");
            }

            // Load every product in the cart with ONE query
            var products = await DbContext.Products
                .Include(p => p.Category)
                .Where(p => productIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id);          // lets us look products up by id below

            // Check each line and build the sale
            var sale = new SaleEntity { Date = DateTime.Now };

            foreach (var line in request.Items)
            {
                if (!products.TryGetValue(line.ProductId, out var product))
                {
                    return NotFound($"Product with id {line.ProductId} does not exist.");
                }
                if (product.Quantity < line.Quantity)
                {
                    return Conflict($"Not enough '{product.Name}' in stock ({product.Quantity} left).");
                }

                // Make the product info stay the same even if it is edited later or even removed
                sale.Items.Add(new SaleItemEntity
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Category = product.Category.Name,
                    UnitPrice = product.Price,
                    Quantity = line.Quantity
                });

                product.Quantity -= line.Quantity;
            }

            // Totals, calculated by the server, never trusted from the client
            sale.SubTotal = sale.Items.Sum(i => i.UnitPrice * i.Quantity);
            sale.Tax = Math.Round(sale.SubTotal * TaxRate, 2, MidpointRounding.AwayFromZero); // same rounding as the WPF preview
            sale.Total = sale.SubTotal + sale.Tax;

            // Save everything in one go (one transaction)
            DbContext.Sales.Add(sale);
            await DbContext.SaveChangesAsync();

            // Return the receipt
            var saleDto = new SaleDto(
                sale.Id,
                sale.Date,
                sale.Items.Select(i => new SaleItemDto(
                    i.ProductId, i.ProductName, i.Category, i.UnitPrice, i.Quantity,
                    i.UnitPrice * i.Quantity)).ToList(),
                sale.SubTotal,
                sale.Tax,
                sale.Total);

            return Created($"/api/sales/{sale.Id}", saleDto);
        }

    }
}
