using AccountApi.Model.Domain;
using Microsoft.EntityFrameworkCore;

namespace AccountApi.Data
{
    public class AccountDbContext : DbContext
    {
        public AccountDbContext(DbContextOptions<AccountDbContext> options) : base(options) {}

        public DbSet<AccountModel> Accounts { get; set; }
    }
}
