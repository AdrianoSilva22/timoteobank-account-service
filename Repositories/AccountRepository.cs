using Microsoft.EntityFrameworkCore;
using TimoteoBank.AccountService.Entities;

public class AccountDbContext : DbContext
{
    public DbSet<Account> Accounts => Set<Account>();

    public AccountDbContext(DbContextOptions<AccountDbContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<Account>(e =>
        {
            e.HasKey(a => a.Id);
            e.HasIndex(a => a.UserId).IsUnique();
            e.Property(a => a.Balance).HasPrecision(18, 2);
        });
    }
}