using Fridge_Web_API.Data;
using Fridge_Web_API.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fridge_Web_API.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _context.Products.ToListAsync();
            return Ok(products);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(Guid id, [FromBody] Product product)
        {
            var current = await _context.Products.FindAsync(id);
            if (current == null) return NotFound("Product not found");

            current.Name = product.Name;
            current.DefaultQuantity = product.DefaultQuantity;
            current.ImageUrl = product.ImageUrl;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost("restore-defaults")]
        public async Task<IActionResult> RestoreZeroQuantity()
        {
            await _context.Database.ExecuteSqlRawAsync("EXEC RestoreZeroQuantityProducts");
            return Ok("Product with zero quantity were restored");
        }
    }
}
