using E_Commerce.Domain.Entities;
using System.Reflection;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructures.DBContext
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Domain.Entities.ProductType> Types { get; set; }
        public DbSet<Brand> Brands { get; set; }
    }
}
