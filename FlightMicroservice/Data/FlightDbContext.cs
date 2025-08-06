using FlightMicroservice.Model;
using Microsoft.EntityFrameworkCore;

namespace FlightMicroservice.Data
{
    public class FlightDbContext : DbContext
    {

        public FlightDbContext(DbContextOptions<FlightDbContext> options) : base(options)
        { }



        public DbSet<Flight> Flights { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Flight>().HasKey(f => f.Id); // Ensure primary key is set
            base.OnModelCreating(modelBuilder);
        }
    }
}
