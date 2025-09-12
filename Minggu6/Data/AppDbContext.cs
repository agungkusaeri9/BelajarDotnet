using Microsoft.EntityFrameworkCore;
using Minggu6.Models;

namespace Minggu6.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options)
           : base(options)
        {
        }

        public DbSet<Pegawai> Pegawais { get; set; }

    }
}
