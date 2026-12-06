namespace Store.Features.V1.Products.DTO
{
    public class GetProductDetailsDTO
    {
        public Guid Id { get; set; }

        public string Name { get; set; }
        public string Description { get; set; }
        public ProductCategoryDTO Category { get; set; }
        public string? ImageUrl { get; set; }

        public short Inventory { get; set; }

        public decimal Price { get; set; }

    }
}
