using Microsoft.EntityFrameworkCore;
using RestorantApi.Data.Configs;
using RestorantApi.Modules;

namespace RestorantApi.Data
{
    public class RestorantDbContext : DbContext
    {
        public RestorantDbContext(DbContextOptions<RestorantDbContext> options)
            : base(options)
        {
        }

        public DbSet<Menu> Menus { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new MenuConfiguration());
            modelBuilder.ApplyConfiguration(new ProductConfiguration());

            base.OnModelCreating(modelBuilder);
        }
    }
}