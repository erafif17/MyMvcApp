using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MyMvcApp2.Data
{
    public class AppDbContext(DbContextOptions options) : IdentityDbContext(options)
    {
    }
}
