using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ZooProject.Models
{
    public class ZooDbContextFactory : IDesignTimeDbContextFactory<ZooDbContext>
    {
        public ZooDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ZooDbContext>();
            optionsBuilder.UseNpgsql("Host=localhost;Database=ZooDb;Username=postgres;Password=7745");

            return new ZooDbContext(optionsBuilder.Options);
        }
    }
}