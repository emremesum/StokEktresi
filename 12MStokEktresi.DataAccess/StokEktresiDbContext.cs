using _12MStokEktresi.DataAccess.EntityModels;
using Microsoft.EntityFrameworkCore;

namespace _12MStokEktresi.DataAccess
{


    public class StokEktresiDbContext : DbContext
    {
        public StokEktresiDbContext(DbContextOptions<StokEktresiDbContext> options) : base(options)
        { 
        
        }
      


        public DbSet<StokEktresiRow> Sti { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StokEktresiRow>().HasNoKey();
            base.OnModelCreating(modelBuilder);
        }
    }


}
