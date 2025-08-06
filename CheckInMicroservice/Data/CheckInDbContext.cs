using CheckInMicroservice.Model;
using Microsoft.EntityFrameworkCore;

namespace CheckInMicroservice.Data
{
    public class CheckInDbContext:DbContext
    {
        public CheckInDbContext(DbContextOptions<CheckInDbContext> options) : base(options) { }

        public DbSet<CheckIn> Checkins { get; set; }
    }
}
