using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ITBOOSTUP.USM.Infrastructure.Contexts
{
    public partial class AppDbContext : DbContext
    {
        public readonly IDomainEventDispatcher _dispatcher;
        public AppDbContext(DbContextOptions<AppDbContext> options, IDomainEventsDispatcher dispatcher):base (Options)
        {
            _dispatcher = dispatcher;
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>
            optionsBuilder.UseSqlServer("");

       
    }
}
