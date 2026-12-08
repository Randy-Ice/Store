namespace Store.Features.V1.OrderItems
{
    public class OrderItem
    {
        public Guid Id { get; set; }
        //public Guid OrderId { get; set; }
        public List<Guid> ProductsID { get; set; }
        public short Quantity { get; set; }
        public Decimal Price { get; set; }

        //nav properties
        //public Order Order {get;set;}
    }
}
