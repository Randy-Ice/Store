using System.ComponentModel.DataAnnotations;

namespace Store.Features.V1.Customers.DTO
{
    public class CustomerProductReviewDetails
    {

        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        public DateOnly DateOfBirth { get; set; }// useful for future if product has age restrictions
        [Required]
        public string Email { get; set; }
        [Required]
        public string Location { get; set; } //Add entity for location for future, 1 to 1
    }
}
