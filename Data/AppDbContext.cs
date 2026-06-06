using Microsoft.EntityFrameworkCore;
using SalaryManagement.Models;

namespace SalaryManagement.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<EmployeeSalary> EmployeeSalaries { get; set; }
    }
}