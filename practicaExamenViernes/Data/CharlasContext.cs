using Microsoft.EntityFrameworkCore;
using practicaExamenViernes.Models;

namespace practicaExamenViernes.Data
{
    public class CharlasContext : DbContext
    {
        public CharlasContext(DbContextOptions<CharlasContext> options) : base(options)
        {
        }

        public DbSet<Charla> Charlas { get; set; }
    }
}
