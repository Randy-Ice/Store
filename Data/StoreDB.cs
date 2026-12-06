using Microsoft.EntityFrameworkCore;

namespace Store.Data
{
    public class StoreDB : DbContext
    {
        public StoreDB(DbContextOptions<StoreDB> options) : base(options)
        {

        }
    }
}
