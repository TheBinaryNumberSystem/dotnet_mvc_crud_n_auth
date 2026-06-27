using Microsoft.EntityFrameworkCore;

namespace StudentManagementSystem.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Student> Students // here Students is the name of the table in the database
        {
            get; set;
        }
}
}
