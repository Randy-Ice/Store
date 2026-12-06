namespace Store.Features.V1.Reviews.DTO
{
    public class GetReviewsDTO
    {
        public Guid Id { get; set; }

        public Guid CustomerId { get; set; }

        public Guid ProductId { get; set; }

        public string Comment { get; set; }
        public string? CustomerImage { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
