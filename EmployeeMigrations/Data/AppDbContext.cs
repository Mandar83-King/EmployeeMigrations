using Microsoft.EntityFrameworkCore;
using EmployeeMigrations.Models;

namespace EmployeeMigrations.Data
{
    public class AppDbContext : DbContext // inheriting from dbcontext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; } = null!;
    }
}
