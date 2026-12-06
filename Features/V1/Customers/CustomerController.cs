using Mapster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Store.Data;
using Store.Features.V1.Customers.DTO;

namespace Store.Features.V1.Customers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly StoreDB _db;
        public CustomerController(StoreDB db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var customers = await _db.Customers
                .AsNoTracking()
                .ToListAsync();
            return Ok(customers.Adapt<IEnumerable<GetCustomerSimpleDTO>>());
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == id);
            if (customer == null)
            {
                return NotFound();
            }
            return Ok(customer.Adapt<GetCustomerDetailsDTO>());
        }

        [HttpGet("{id}/reviews")]
        public async Task<IActionResult> GetCustomerReviews(Guid id)
        {
            var customer = await _db.Customers
                .Include(r => r.Reviews)
                    .ThenInclude(p => p.Product)
                    .ThenInclude(c => c.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
            if (customer == null)
            {
                return NotFound();
            }
            return Ok(customer.Reviews.Adapt<IEnumerable<CustomerReviewsDTO>>());

        }

        //[HttpGet("{id}/orders")]
        //public async Task<IActionResult> GetCustomerOrders(Guid id)
        //{
        //    //.Include(o => o.Orders)//then include product / category?
        //    var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == id);
        //    if (customer == null)
        //    {
        //        return NotFound();
        //    }
        //    //var orders = await _db.Orders.Where(o => o.CustomerId == id).ToListAsync();
        //    //return Ok(orders);
        //}

        [HttpPost]
        public async Task<IActionResult> Post(CustomerProductReviewDetails dto)
        {
            var customer = dto.Adapt<Customer>();
            await _db.Customers.AddAsync(customer);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer.Adapt<GetCustomerDetailsDTO>());
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, CustomerProductReviewDetails dto)
        {
            var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == id);
            if (customer == null)
            {
                return NotFound();
            }
            dto.Adapt(customer);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == id);
            if (customer == null)
            {
                return NotFound();
            }
            _db.Customers.Remove(customer);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
