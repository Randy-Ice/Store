using System.ComponentModel.DataAnnotations;

namespace Store.Features.V1.Categories
{
    public class Category
    {
        public Guid Id { get; set; }
        [Required]
        [MinLength(3, ErrorMessage = "Category name must be at least 3 characters long")]
        public string Name { get; set; }

    }
}
