using Microsoft.EntityFrameworkCore;
using TestC1MVC.Models;

namespace TestC1MVC.Data
{
    public class EmployeeDbContext : DbContext
    {
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options)
        {

        }

        public DbSet<Employees> Employees { get; set; }
    }

}
