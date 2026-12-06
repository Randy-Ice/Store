using System.ComponentModel.DataAnnotations;

namespace Store.Features.V1.Reviews.DTO
{
    public class CreateReviewsDTO
    {

        [Required]
        public Guid CustomerId { get; set; }
        [Required]
        public Guid ProductId { get; set; }
        [Required]
        [MinLength(15, ErrorMessage = "A review should be longer than 15 char long")]
        public string Comment { get; set; }
        public string? CustomerImage { get; set; }

    }
}
