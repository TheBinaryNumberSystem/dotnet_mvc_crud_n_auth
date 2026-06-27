using EmployeeManagement.API.Models;
using EmployeeManagement.API.Models.DTOs;
using EmployeeManagement.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeesController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<EmployeeDto>>>> GetAll()
    {
        var result = await _employeeService.GetAllEmployeesAsync();
        return Ok(ApiResponse<IEnumerable<EmployeeDto>>.SuccessResponse(result, "Employees retrieved successfully."));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<EmployeeDto>>> GetById(int id)
    {
        var result = await _employeeService.GetEmployeeByIdAsync(id);
        return Ok(ApiResponse<EmployeeDto>.SuccessResponse(result, $"Employee with ID {id} retrieved successfully."));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<EmployeeDto>>> Create([FromBody] CreateEmployeeDto createDto)
    {
        var result = await _employeeService.CreateEmployeeAsync(createDto);
        return CreatedAtAction(
            nameof(GetById), 
            new { id = result.Id }, 
            ApiResponse<EmployeeDto>.SuccessResponse(result, "Employee created successfully.")
        );
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<EmployeeDto>>> Update(int id, [FromBody] UpdateEmployeeDto updateDto)
    {
        var result = await _employeeService.UpdateEmployeeAsync(id, updateDto);
        return Ok(ApiResponse<EmployeeDto>.SuccessResponse(result, $"Employee with ID {id} updated successfully."));
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        await _employeeService.DeleteEmployeeAsync(id);
        return Ok(ApiResponse<object>.SuccessResponse(null, $"Employee with ID {id} deleted successfully."));
    }
}
