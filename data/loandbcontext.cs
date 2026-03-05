using Microsoft.EntityFrameworkCore;
using LoanSystemApi.Models;

namespace LoanSystemApi.Data
{
    public class LoanDbContext : DbContext
    {
        public LoanDbContext(DbContextOptions<LoanDbContext> options) : base(options) { }

        public DbSet<Borrower> Borrowers { get; set; } = null!;
        public DbSet<Loan> Loans { get; set; } = null!;
        public DbSet<Payment> Payments { get; set; } = null!;
    }
}
