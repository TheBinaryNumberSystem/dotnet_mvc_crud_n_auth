using EmployeeManagement.API.Models.DTOs;

namespace EmployeeManagement.API.Services;

public interface IEmployeeService
{
    Task<IEnumerable<EmployeeDto>> GetAllEmployeesAsync();
    Task<EmployeeDto> GetEmployeeByIdAsync(int id);
    Task<EmployeeDto> CreateEmployeeAsync(CreateEmployeeDto createDto);
    Task<EmployeeDto> UpdateEmployeeAsync(int id, UpdateEmployeeDto updateDto);
    Task DeleteEmployeeAsync(int id);
}
