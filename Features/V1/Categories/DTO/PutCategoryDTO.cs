using System.ComponentModel.DataAnnotations;

namespace Store.Features.V1.Categories.DTO
{
    public class PutCategoryDTO
    {

        [Required]
        [MinLength(3, ErrorMessage = "Category name must be at least 3 characters long")]
        public string Name { get; set; }

    }
}
