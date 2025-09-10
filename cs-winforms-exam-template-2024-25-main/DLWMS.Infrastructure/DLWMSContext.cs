using DLWMS.Data;
using DLWMS.Data.IB220292;
using Microsoft.EntityFrameworkCore;

using System.Configuration;

namespace DLWMS.Infrastructure
{
    public class DLWMSContext : DbContext
    {
      
        private string konekcijskiString = ConfigurationManager.ConnectionStrings["DLWMSBaza"].ConnectionString;
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite(konekcijskiString);
        }

        public DbSet<Student> Studenti { get; set; }
        public DbSet<Grad> Gradovi { get; set; }
        public DbSet<Drzava> Drzave { get; set; }
        public DbSet<Spol> Spol { get; set; }
        public DbSet<UniverzitetiIB220292> UniverzitetiIB220292 { get; set; }
        public DbSet<RazmjeneIB220292> RazmjeneIB220292 { get; set; }
        
    }
}
