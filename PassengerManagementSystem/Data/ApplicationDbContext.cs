using Microsoft.EntityFrameworkCore;
using PassengerManagementSystem.Models;

namespace PassengerManagementSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Passenger> Passengers { get; set; }
    }
}