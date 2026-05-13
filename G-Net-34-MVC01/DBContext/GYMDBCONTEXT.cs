using G_Net_34_MVC01.Models;
using Microsoft.EntityFrameworkCore;

namespace G_Net_34_MVC01.DBContext
{
    public class GYMDBCONTEXT:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer($"server=.;database=gymg3;trusted_connection =true;trustservercertificate=true;");
        }
        public DbSet<Plan> plans { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration<Plan>(new configuration.planconfiguration());
        }

    }
}
