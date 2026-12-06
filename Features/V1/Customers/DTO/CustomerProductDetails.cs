using Store.Features.V1.Products.DTO;

namespace Store.Features.V1.Customers.DTO
{
    public class CustomerProductDetails
    {
        public Guid Id { get; set; }

        public string Name { get; set; }
        public ProductCategoryDTO Category { get; set; }

        public string? ImageUrl { get; set; }


    }
}
