using Mapster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Store.Data;
using Store.Features.V1.Reviews.DTO;

namespace Store.Features.V1.Reviews
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        private readonly StoreDB _db;
        public ReviewController(StoreDB db)
        {
            _db = db;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateReviewsDTO dto)
        {
            var review = dto.Adapt<Review>();
            await _db.AddAsync(review);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, PutReviewsDTO dto)
        {
            var review = await _db.Reviews.FirstOrDefaultAsync(x => x.Id == id);
            if (review == null)
            {
                return NoContent();
            }
            dto.Adapt(review);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var review = await _db.Reviews.FirstOrDefaultAsync(x => x.Id == id);
            if (review == null)
            {
                return NoContent();
            }
            _db.Remove(review);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
