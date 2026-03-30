using Microsoft.EntityFrameworkCore;
using StudentmanagementsystemFunctionapp.Model;

namespace StudentmanagementsystemFunctionapp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Students => Set<Student>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Data Source=localhost\\SQLEXPRESS01;Initial Catalog=StudentDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;");
            }
        }
    }
}