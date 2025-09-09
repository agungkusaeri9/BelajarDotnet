using Microsoft.EntityFrameworkCore;
using Minggu3.Entities;

namespace Minggu3.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Category> Categories { get; set; }
    }
}
