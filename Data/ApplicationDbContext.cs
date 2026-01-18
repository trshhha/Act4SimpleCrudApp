using Microsoft.EntityFrameworkCore;
using Act4SimpleCrudApp.Models.Entities;

namespace Act4SimpleCrudApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        public DbSet<Employee> Employees { get; set; }
    }
}