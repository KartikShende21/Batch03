using crud.Models;
using Microsoft.EntityFrameworkCore;

namespace crud.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Student>Students { get; set; }
    }
}
