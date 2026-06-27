// Step-2: Creating AppDbContext class in Data folder to configure the database connection and define the DbSet for Employee entity

using Microsoft.EntityFrameworkCore;
using EmployeeManagement.API.Models;

namespace EmployeeManagement.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Employee> Employees { get; set; } //this will be our table name in the database
}

/*
When you run:

dotnet ef migrations add InitialCreate
dotnet ef database update

EF Core will create:

Database: EmployeeDb

and inside it:

Table: Employees
*/