using System.ComponentModel.DataAnnotations;

namespace Store.Features.V1.Reviews.DTO
{
    public class PutReviewsDTO
    {

        [Required]
        [MinLength(15, ErrorMessage = "A review should be longer than 15 char long")]
        public string Comment { get; set; }
        public string? CustomerImage { get; set; }

    }
}
