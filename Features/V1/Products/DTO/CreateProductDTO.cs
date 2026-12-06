using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Store.Features.V1.Products.DTO
{
    public class CreateProductDTO
    {

        [Required]
        public string Name { get; set; }
        public string Description { get; set; }
        public Guid CategoryId { get; set; }
        public string? ImageUrl { get; set; }
        [Required]
        public short Inventory { get; set; }
        [Required]
        [Precision(6, 2)] //max price 9999.99
        public decimal Price { get; set; }

    }
}
