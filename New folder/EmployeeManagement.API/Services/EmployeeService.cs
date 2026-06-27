using EmployeeManagement.API.Models;
using EmployeeManagement.API.Models.DTOs;
using EmployeeManagement.API.Models.Exceptions;
using EmployeeManagement.API.Repositories;

namespace EmployeeManagement.API.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _repository;

    public EmployeeService(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<EmployeeDto>> GetAllEmployeesAsync()
    {
        var employees = await _repository.GetAllAsync();
        return employees.Select(MapToDto);
    }

    public async Task<EmployeeDto> GetEmployeeByIdAsync(int id)
    {
        var employee = await _repository.GetByIdAsync(id);
        if (employee == null)
        {
            throw new NotFoundException($"Employee with ID {id} was not found.");
        }

        return MapToDto(employee);
    }

    public async Task<EmployeeDto> CreateEmployeeAsync(CreateEmployeeDto createDto)
    {
        // Check email uniqueness first
        if (await _repository.ExistsByEmailAsync(createDto.Email))
        {
            throw new DuplicateKeyException($"Employee with Email '{createDto.Email}' already exists.");
        }

        var employee = new Employee
        {
            Id = createDto.Id ?? 0,
            Name = createDto.Name,
            Email = createDto.Email,
            Department = createDto.Department,
            Salary = createDto.Salary
        };

        var createdEmployee = await _repository.AddAsync(employee);
        return MapToDto(createdEmployee);
    }

    public async Task<EmployeeDto> UpdateEmployeeAsync(int id, UpdateEmployeeDto updateDto)
    {
        var existingEmployee = await _repository.GetByIdAsync(id);
        if (existingEmployee == null)
        {
            throw new NotFoundException($"Employee with ID {id} was not found.");
        }

        // Validate email uniqueness excluding this employee
        if (await _repository.ExistsByEmailAsync(updateDto.Email, id))
        {
            throw new DuplicateKeyException($"Employee with Email '{updateDto.Email}' already exists.");
        }

        // Update fields, ignoring any ID changes since ID is read-only
        existingEmployee.Name = updateDto.Name;
        existingEmployee.Email = updateDto.Email;
        existingEmployee.Department = updateDto.Department;
        existingEmployee.Salary = updateDto.Salary;

        var updatedEmployee = await _repository.UpdateAsync(existingEmployee);
        return MapToDto(updatedEmployee);
    }

    public async Task DeleteEmployeeAsync(int id)
    {
        var deleted = await _repository.DeleteAsync(id);
        if (!deleted)
        {
            throw new NotFoundException($"Employee with ID {id} was not found.");
        }
    }

    private static EmployeeDto MapToDto(Employee employee)
    {
        return new EmployeeDto
        {
            Id = employee.Id,
            Name = employee.Name,
            Email = employee.Email,
            Department = employee.Department,
            Salary = employee.Salary
        };
    }
}
