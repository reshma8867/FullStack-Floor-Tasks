using Microsoft.EntityFrameworkCore;
using SecureAuth.Domain.Entities;

namespace SecureAuth.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();

        public DbSet<PasswordHistory> PasswordHistories => Set<PasswordHistory>();

        public async Task AddPasswordHistoryAsync(PasswordHistory history)
        {
            await PasswordHistories.AddAsync(history);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.HasIndex(x => x.Email)
                    .IsUnique();

                entity.Property(x => x.Email)
                    .IsRequired();

                entity.Property(x => x.PasswordHash)
                    .IsRequired();
            });

            modelBuilder.Entity<PasswordHistory>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.PasswordHash)
                    .IsRequired();

                entity.HasOne(x => x.User)
                    .WithMany(x => x.PasswordHistories)
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
