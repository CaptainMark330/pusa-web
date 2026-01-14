using Microsoft.EntityFrameworkCore;
using PusaWeb.Models;

namespace PusaWeb.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

       public DbSet<Pusa> MgaPusa { get; set; }

    }
}
