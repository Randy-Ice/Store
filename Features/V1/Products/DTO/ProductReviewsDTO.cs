using Store.Features.V1.Customers.DTO;

namespace Store.Features.V1.Products.DTO
{
    public class ProductReviewsDTO
    {
        public Guid Id { get; set; }

        //public Guid CustomerId { get; set; }
        public GetCustomerSimpleDTO Customer { get; set; }

        //public Guid ProductId { get; set; }

        public string Comment { get; set; }
        public string? CustomerImage { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
