using IBT.Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace IBT.Data
{
    public class UnrestrictedAppDbContext : DbContext
    {
        public UnrestrictedAppDbContext(DbContextOptions<UnrestrictedAppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            // Only soft-delete filter — no user-context filtering
            entity.HasQueryFilter(u => !u.IsDeleted);
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.Roles).HasConversion<int>();
        });
    }
    }
}