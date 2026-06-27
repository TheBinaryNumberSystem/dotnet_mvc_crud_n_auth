// Step-1: Creating databse schema for Employee entity in Models folder

/*
In MERN, it's equivalent to mongodb schema like user.model.js, listing.model.js, etc. In .NET, we use models to represent the structure of data in our application. The Employee class is a model that represents an employee entity with properties such as Id, Name, Department, and Salary. This model can be used to interact with a database or to transfer data between different layers of the application.
*/
namespace EmployeeManagement.API.Models;
public class Employee
{
    public int? Id { get; set; }
    public string Name { get; set; }
    public string Department { get; set; }
    public decimal Salary { get; set; }
}