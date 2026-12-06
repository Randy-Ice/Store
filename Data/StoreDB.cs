using Microsoft.EntityFrameworkCore;
using Store.Features.V1.Categories;
using Store.Features.V1.Customers;
using Store.Features.V1.Products;
using Store.Features.V1.Reviews;

namespace Store.Data
{
    public class StoreDB : DbContext
    {
        public StoreDB(DbContextOptions<StoreDB> options) : base(options)
        {

        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Review> Reviews { get; set; }
    }
}
