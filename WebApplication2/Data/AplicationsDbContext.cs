using Microsoft.EntityFrameworkCore;
using WebApplication2.Data.Models;


namespace WebApplication2.Data
{
    public class AplicationsDbContext : DbContext
    {
        public AplicationsDbContext(DbContextOptions<AplicationsDbContext> options) : base(options)
        {
        }

        public DbSet<Cat> Cats { get; set; }
    }
}
