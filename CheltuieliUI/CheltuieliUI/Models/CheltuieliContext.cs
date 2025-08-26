using Microsoft.EntityFrameworkCore;

namespace CheltuieliUI.Models
{
    public class CheltuieliContext : DbContext
    {
        public CheltuieliContext(DbContextOptions<CheltuieliContext> options)
            : base(options)
        {
        }

        public DbSet<Cheltuiala> Cheltuieli { get; set; }
        public DbSet<Categorie> Categorii { get; set; }
    }
}
