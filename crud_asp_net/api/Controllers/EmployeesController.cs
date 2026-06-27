using EmployeeManagement.API.Data;
using EmployeeManagement.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers;


[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
  private readonly AppDbContext _context;

  public EmployeesController(AppDbContext context)
  {
    _context = context;
  }


  [HttpGet]
  public IActionResult GetEmployees()
  {
    var employees = _context.Employees.ToList();
    return Ok(employees);
  }


  [HttpPost]
  public IActionResult CreateEmployee(Employee employee)
  {
    if (employee.Salary <= 0)
    {
      return BadRequest("Employee salary must be greater than zero.");
    }

// save the employee to the database after passing through all the
//business logic checks and validations
    _context.Employees.Add(employee);
    _context.SaveChanges();
    return Ok(employee);
  }

  [HttpPut("{id}")]
public IActionResult UpdateEmployee(int id, Employee employee)
{
    var existingEmployee = _context.Employees.FirstOrDefault(e => e.Id == id);

    if (existingEmployee == null)
    {
        return NotFound("Employee not found.");
    }

    if (string.IsNullOrWhiteSpace(employee.Name))
    {
        return BadRequest("Name is required.");
    }

    if (string.IsNullOrWhiteSpace(employee.Department))
    {
        return BadRequest("Department is required.");
    }

    if (employee.Salary <= 0)
    {
        return BadRequest("Salary must be greater than zero.");
    }

    existingEmployee.Name = employee.Name;
    existingEmployee.Department = employee.Department;
    existingEmployee.Salary = employee.Salary;

    _context.SaveChanges();

    return Ok(existingEmployee);
}


  [HttpPatch("{id}")]
  public IActionResult PatchEmployee(int id, Employee employee)
  {
   var existingEmployee = _context.Employees.FirstOrDefault(e => e.Id == id);

    if (existingEmployee == null)
    {
        return NotFound("Employee not found.");
    }

    if (!string.IsNullOrWhiteSpace(employee.Name))
    {
        existingEmployee.Name = employee.Name;
    }

    if (!string.IsNullOrWhiteSpace(employee.Department))
    {
        existingEmployee.Department = employee.Department;
    }

    if (employee.Salary > 0)
    {
        existingEmployee.Salary = employee.Salary;
    }

    _context.SaveChanges();

    return Ok(existingEmployee);
  }


  [HttpDelete("{id}")]
  public IActionResult DeleteEmployee(int id)
  {
    var employee = _context.Employees.FirstOrDefault(e => e.Id == id);
    if (employee == null)
    {
      return NotFound("Employee not found.");
    }

    _context.Employees.Remove(employee);
    _context.SaveChanges();
    return Ok("Employee deleted successfully.");
  }
}


// now run:
// dotnet run