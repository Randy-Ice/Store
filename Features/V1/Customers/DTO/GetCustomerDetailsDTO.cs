namespace Store.Features.V1.Customers.DTO
{
    public class GetCustomerDetailsDTO
    {
        public Guid Id { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }
        public DateOnly DateOfBirth { get; set; }// useful for future if product has age restrictions

        public string Email { get; set; }

        public string Location { get; set; } //Add entity for location for future, 1 to 1
    }
}
