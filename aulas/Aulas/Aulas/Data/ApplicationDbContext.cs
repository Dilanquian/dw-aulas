using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Aulas.Models;

namespace Aulas.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<Aulas.Models.Degree> Degree { get; set; } = default!;
        public DbSet<Aulas.Models.Course> Course { get; set; } = default!;
    }
}
