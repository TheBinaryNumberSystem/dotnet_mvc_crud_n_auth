// Step-4: Configuring Program.cs file to use the connection string from appsettings.json file

using EmployeeManagement.API.Data; // AppDbContext namespace
using Microsoft.EntityFrameworkCore; // EF Core extension methods (UseSqlServer)

var builder = WebApplication.CreateBuilder(args); // Create the app builder and load configuration

// Add services to the container.
builder.Services.AddControllers(); // Register API controllers with dependency injection

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))); // Configure EF Core to use SQL Server and the named connection string

var app = builder.Build(); // Build the web application pipeline

app.MapControllers(); // Map controller routes so HTTP requests are handled

app.Run(); // Start the application and listen for requests