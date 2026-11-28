using EmployeeManagerApp.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagerApp.Data
{

    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Add your DbSet properties here, e.g.:
        public DbSet<Employee> Employees { get; set; }
    }
}
    
