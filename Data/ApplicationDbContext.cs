using Microsoft.EntityFrameworkCore;
using EmployeeManagerApp.Models;

namespace EmployeeManagerApp.Data
{
    public class ApplicationDbContext : DbContext // inherits from EF Core's built-in class, which knows how to talk to a database
    {
        // constructor
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        
      // represents the Employees table
      public DbSet<Employee> Employees { get; set; }
      public DbSet<Equipment> Equipment { get; set; }  
    }
}