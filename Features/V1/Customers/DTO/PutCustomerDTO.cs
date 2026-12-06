using System.ComponentModel.DataAnnotations;

namespace Store.Features.V1.Customers.DTO
{
    public class PutCustomerDTO
    {

        [Required]
        public string Email { get; set; }
        [Required]
        public string Location { get; set; } //Add entity for location for future, 1 to 1
    }
}
