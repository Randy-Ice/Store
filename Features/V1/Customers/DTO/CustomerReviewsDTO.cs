namespace Store.Features.V1.Customers.DTO
{
    public class CustomerReviewsDTO
    {
        public Guid Id { get; set; }


        public CustomerProductDetails Product { get; set; }


        public string Comment { get; set; }
        public string? CustomerImage { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }


    }
}
