using Microsoft.EntityFrameworkCore;
using Store.Features.V1.Reviews;
using System.ComponentModel.DataAnnotations;

namespace Store.Features.V1.Customers
{
    [Index(nameof(FirstName))]
    [Index(nameof(LastName))]
    [Index(nameof(Email))]
    public class Customer
    {

        public Guid Id { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        public DateOnly DateOfBirth { get; set; }// useful for future if product has age restrictions
        [Required]
        public string Email { get; set; }
        [Required]
        public string Location { get; set; } //Add entity for location for future, 1 to 1
        public List<Review> Reviews { get; set; }
    }
}
