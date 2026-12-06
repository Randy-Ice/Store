namespace Store.Features.V1.Products.DTO
{
    public class GetProductSimpleDTO
    {
        public Guid Id { get; set; }

        public string Name { get; set; }
        public ProductCategoryDTO Category { get; set; }

        public string? ImageUrl { get; set; }

        public short Inventory { get; set; }

        public decimal Price { get; set; }
        /// <summary>
        /// Gets or sets the reviews for the store.
        /// </summary>
        //public List<ReviewDTO> Reviews { get; set; } = new();
    }
}
