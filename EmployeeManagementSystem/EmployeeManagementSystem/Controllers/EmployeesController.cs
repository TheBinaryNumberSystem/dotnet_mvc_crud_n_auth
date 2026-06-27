using EmployeeManagementSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeesController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            // C#
            //var conn = _context.Database.GetDbConnection();
            //return Content($"DataSource: {conn.DataSource}\nDatabase: {conn.Database}\nConnStr: {conn.ConnectionString}");
            //     var tables = _context.Database
            //.SqlQueryRaw<string>("SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES")
            //.ToList();

            //     return Content(string.Join(", ", tables));
            //var connection = _context.Database.GetDbConnection();

            //return Content(
            //    $"Server: {connection.DataSource}\n" +
            //    $"Database: {connection.Database}"
            //);
            //var dbName = _context.Database.GetDbConnection().Database;
            //return Content($"Connected Database: {dbName}");

            //return Content("Employees Controller Working!");
            var employees = _context.Employees.ToList();
            return View(employees);

        }
    }
}
