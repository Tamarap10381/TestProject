using Microsoft.EntityFrameworkCore;
using TestProject.Domain.Roles;
using TestProject.Domain.Transactions;
using TestProject.Domain.Users;

namespace TestProject.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    public DbSet<Role> Roles => Set<Role>();

    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("TestProjectUsers");
            entity.HasKey(user => user.Id);
            entity.Property(user => user.UserName).HasMaxLength(100).IsRequired();
            entity.HasIndex(user => user.UserName).IsUnique();
            entity.Property(user => user.PasswordHash).IsRequired();

            entity
                .HasMany(user => user.Roles)
                .WithMany(role => role.Users)
                .UsingEntity("TestProjectUserRoles");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("TestProjectRoles");
            entity.HasKey(role => role.Id);
            entity.Property(role => role.Name).HasMaxLength(50).IsRequired();
            entity.HasIndex(role => role.Name).IsUnique();
            entity.HasData(
                new Role { Id = 1, Name = RoleNames.Operator },
                new Role { Id = 2, Name = RoleNames.Controller });
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.ToTable("TestProjectTransactions");
            entity.HasKey(transaction => transaction.Id);
            entity.Property(transaction => transaction.Amount).HasPrecision(18, 2);
            entity.Property(transaction => transaction.Currency).HasMaxLength(3).IsRequired();
            entity.Property(transaction => transaction.Description).HasMaxLength(500).IsRequired();
            entity.Property(transaction => transaction.Status).HasConversion<string>().HasMaxLength(30);

            entity
                .HasOne(transaction => transaction.RequestedByUser)
                .WithMany()
                .HasForeignKey(transaction => transaction.RequestedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity
                .HasOne(transaction => transaction.AuthorizedByUser)
                .WithMany()
                .HasForeignKey(transaction => transaction.AuthorizedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
