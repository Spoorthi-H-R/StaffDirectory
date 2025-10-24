using Microsoft.EntityFrameworkCore;
using StaffDirectory.API.Models;

namespace StaffDirectory.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Staff> Staffs => Set<Staff>();
        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Staff>().HasData(
                new Staff { Id = 1, FullName = "Alice Johnson", Position = "Developer", Department = "Engineering", Email = "alice@example.com", Phone = "1234567890" },
                new Staff { Id = 2, FullName = "Bob Singh", Position = "HR Manager", Department = "Human Resources", Email = "bob@example.com", Phone = "0987654321" }
            );
        }
    }
}
