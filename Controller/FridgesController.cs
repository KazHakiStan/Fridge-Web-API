using Fridge_Web_API.Data;
using Fridge_Web_API.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fridge_Web_API.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class FridgesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FridgesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetFridges()
        {
            var fridges = await _context.Fridges
                .Include(f => f.Model)
                .Include(f => f.FridgeProducts)
                .ThenInclude(fp => fp.Product)
                .ToListAsync();
            return Ok(fridges);
        }

        [HttpGet("{id}/products")]
        public async Task<IActionResult> GetProductsByFridge(Guid id)
        {
            var products = await _context.FridgeProducts
                .Where(fp => fp.FridgeId == id)
                .Include(fp => fp.Product)
                .ToListAsync();

            return products.Any() ? Ok(products) : NotFound("No products found for this fridge");
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("{id}/products")]
        public async Task<IActionResult> AddProductToFridge(Guid id, [FromBody] FridgeProduct fridgeProduct)
        {
            if (!await _context.Fridges.AnyAsync(f => f.Id == id)) return NotFound("Fridge not found");

            fridgeProduct.Id = Guid.NewGuid();
            fridgeProduct.FridgeId = id;

            _context.FridgeProducts.Add(fridgeProduct);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetProductsByFridge), new { id }, fridgeProduct);
        }

        [HttpDelete("{id}/products/{productId}")]
        public async Task<IActionResult> DeleteProductFromFridge(Guid id, Guid productId)
        {
            var item = await _context.FridgeProducts
                .FirstOrDefaultAsync(fp => fp.FridgeId == id && fp.ProductId == productId);
            if (item == null) return NotFound("Product not found");

            _context.FridgeProducts.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFridge(Guid id, [FromBody] Fridge fridge)
        {
            var current = await _context.Fridges.FindAsync(id);
            if (current == null) return NotFound("Fridge not found");

            current.Name = fridge.Name;
            current.OwnerName = fridge.OwnerName;
            current.ModelId = fridge.ModelId;

            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
