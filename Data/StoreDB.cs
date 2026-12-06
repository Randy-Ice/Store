using Microsoft.EntityFrameworkCore;
using Store.Features.V1.Categories;

namespace Store.Data
{
    public class StoreDB : DbContext
    {
        public StoreDB(DbContextOptions<StoreDB> options) : base(options)
        {

        }
        public DbSet<Category> Categories { get; set; }
    }
}
