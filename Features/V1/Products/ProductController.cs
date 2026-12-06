using Mapster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.EntityFrameworkCore;
using Store.Data;
using Store.Features.V1.Products.DTO;

namespace Store.Features.V1.Products
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly StoreDB _db;
        public ProductController(StoreDB db)
        {
            _db = db;
        }

        [HttpGet]
        [EnableQuery]
        public async Task<IActionResult> Get()
        {
            var products = await _db.Products
                .Include(x => x.Category)
                .OrderBy(x => x.Name)
                .Where(x => x.Inventory > 0)
                .AsNoTracking()
                .ToListAsync();
            return Ok(products.Adapt<IEnumerable<GetProductSimpleDTO>>());
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var product = await _db.Products
                .Include(x => x.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product.Adapt<GetProductDetailsDTO>());
        }

        [HttpGet("{id}/reviews")] //work in progrss
        public async Task<IActionResult> GetProductReviews(Guid id)
        {
            var product = await _db.Products
                .Include(x => x.Category)
                //.Include(x => x.Reviews)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product.Adapt<GetProductDetailsReviewsDTO>());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductDTO dto)
        {
            var product = dto.Adapt<Product>();
            await _db.Products.AddAsync(product);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product.Adapt<GetProductDetailsDTO>());
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, PutProductDTO dto)
        {
            var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            dto.Adapt(product);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            _db.Products.Remove(product);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
