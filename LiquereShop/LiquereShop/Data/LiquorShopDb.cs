using LiquereShop.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace LiquereShop.Data
{
    public class LiquorShopDb : DbContext
    {
        public LiquorShopDb(DbContextOptions options) : base(options) 
        {
            
        }
        public DbSet<User> Users { get; set; }
    }
}

