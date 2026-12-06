namespace Store.Features.V1.Products.DTO
{
    public class GetProductDetailsReviewsDTO
    {
        public Guid Id { get; set; }

        public string Name { get; set; }
        public string Description { get; set; }
        public ProductCategoryDTO Category { get; set; }
        public string? ImageUrl { get; set; }

        public short Inventory { get; set; }

        public decimal Price { get; set; }
        /// <summary>
        /// Gets or sets the reviews for the store.
        /// </summary>
        //public List<ProductReviewsDTO> Reviews { get; set; } = new();
    }
}
