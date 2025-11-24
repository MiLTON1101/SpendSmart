using Microsoft.EntityFrameworkCore;

namespace SpendSmart.Models
{
    public class SpendSmart_DB_Context : DbContext
    {
        public DbSet<Expense> Expenses { get; set; }

        public SpendSmart_DB_Context(DbContextOptions<SpendSmart_DB_Context> options) 
            : base(options)
        {

        }
    }
}
