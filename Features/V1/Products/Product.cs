using Microsoft.EntityFrameworkCore;
using Store.Features.V1.Categories;
using Store.Features.V1.Reviews;
using System.ComponentModel.DataAnnotations;

namespace Store.Features.V1.Products
{
    [Index(nameof(Name))]
    [Index(nameof(CategoryId))]
    public class Product
    {
        public Guid Id { get; set; }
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
        /// <summary>
        /// Gets or sets the reviews for the store.
        /// </summary>
        public List<Review> Reviews { get; set; } = new();

        //nav properties
        public Category Category { get; set; }
    }
}
