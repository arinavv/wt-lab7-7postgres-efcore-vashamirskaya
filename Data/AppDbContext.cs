using Microsoft.EntityFrameworkCore;
using wt_lab7_7postgres_efcore_vashamirskaya.Models;

namespace wt_lab7_7postgres_efcore_vashamirskaya.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<BankAccount> Accounts => Set<BankAccount>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BankAccount>().HasData(
            new BankAccount
            {
                Id = 1,
                OwnerName = "Арина Вашемирская",
                Balance = 1500.75m,
                AccountType = "Сберегательный",
                IsActive = true,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new BankAccount
            {
                Id = 2,
                OwnerName = "Иван Петров",
                Balance = 320.50m,
                AccountType = "Кредитный",
                IsActive = true,
                CreatedAt = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}