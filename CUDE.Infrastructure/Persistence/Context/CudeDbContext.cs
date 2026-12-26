using CUDE.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CUDE.Infrastructure.Persistence.Context
{
    public class CudeDbContext : DbContext
    {
       public CudeDbContext(
       DbContextOptions<CudeDbContext> options)
       : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(CudeDbContext).Assembly);
        }

    }
}