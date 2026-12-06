using Mapster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Store.Data;
using Store.Features.V1.Categories.DTO;

namespace Store.Features.V1.Categories
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly StoreDB _db;
        public CategoryController(StoreDB db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var categories = await _db.Categories.ToListAsync();
            return Ok(categories.Adapt<IEnumerable<GetCategoryDTO>>());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var category = await _db.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (category == null)
            {
                return NotFound();
            }
            return Ok(category.Adapt<GetCategoryDTO>());
        }

        [HttpPost]
        public async Task<IActionResult> Post(CreateCategoryDTO dto)
        {
            var category = dto.Adapt<Category>();
            await _db.Categories.AddAsync(category);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = category.Id }, category.Adapt<GetCategoryDTO>());
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, PutCategoryDTO dto)
        {
            var category = await _db.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (category == null)
            {
                return NotFound();
            }
            dto.Adapt(category);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var category = await _db.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (category == null)
            {
                return NotFound();
            }
            _db.Categories.Remove(category);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
