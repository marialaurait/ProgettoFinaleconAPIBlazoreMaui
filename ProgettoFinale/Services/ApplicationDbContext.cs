using ProgettoFinale.Models;
using Microsoft.EntityFrameworkCore;

namespace ProgettoFinale.Services
{
    public class ApplicationDbContext : DbContext

    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Clienti> Clienti { get; set; }
    }
}
