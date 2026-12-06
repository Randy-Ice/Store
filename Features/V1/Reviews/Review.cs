using Store.Features.V1.Customers;
using Store.Features.V1.Products;
using System.ComponentModel.DataAnnotations;

namespace Store.Features.V1.Reviews
{
    public class Review
    {
        public Guid Id { get; set; }
        [Required]
        public Guid CustomerId { get; set; }
        [Required]
        public Guid ProductId { get; set; }
        [Required]
        [MinLength(15, ErrorMessage = "A review should be longer than 15 char long")]
        public string Comment { get; set; }
        public string? CustomerImage { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        //nav properties
        public Customer Customer { get; set; }
        public Product Product { get; set; }
    }
}
