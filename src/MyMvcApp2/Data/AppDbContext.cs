using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MyMvcApp2.Entities;

namespace MyMvcApp2.Data
{
    public class AppDbContext(DbContextOptions options) : IdentityDbContext(options)
    {
        public DbSet<Employee> Employees { get; set; }
    }
}
