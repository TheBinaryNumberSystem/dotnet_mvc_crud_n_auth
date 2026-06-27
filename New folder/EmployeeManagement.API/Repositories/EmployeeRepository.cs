using System.Data;
using EmployeeManagement.API.Data;
using EmployeeManagement.API.Models;
using EmployeeManagement.API.Models.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.API.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly AppDbContext _context;

    public EmployeeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Employee>> GetAllAsync()
    {
        return await _context.Employees.ToListAsync();
    }

    public async Task<Employee?> GetByIdAsync(int id)
    {
        return await _context.Employees.FindAsync(id);
    }

    public async Task<Employee> AddAsync(Employee employee)
    {
        // Start a serializable transaction to prevent race conditions during ID generation and uniqueness checks
        using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        try
        {
            if (employee.Id > 0)
            {
                // Validate manual ID uniqueness
                if (await _context.Employees.AnyAsync(e => e.Id == employee.Id))
                {
                    throw new DuplicateKeyException($"Employee with ID {employee.Id} already exists.");
                }
            }
            else
            {
                // Auto-generate ID by finding the maximum existing ID and incrementing it by 1
                var maxId = await _context.Employees.MaxAsync(e => (int?)e.Id) ?? 0;
                employee.Id = maxId + 1;
            }

            // Validate email uniqueness inside the transaction
            if (await _context.Employees.AnyAsync(e => e.Email == employee.Email))
            {
                throw new DuplicateKeyException($"Employee with Email '{employee.Email}' already exists.");
            }

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return employee;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<Employee> UpdateAsync(Employee employee)
    {
        _context.Entry(employee).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return employee;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee == null)
        {
            return false;
        }

        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Employees.AnyAsync(e => e.Id == id);
    }

    public async Task<bool> ExistsByEmailAsync(string email, int? excludeId = null)
    {
        if (excludeId.HasValue)
        {
            return await _context.Employees.AnyAsync(e => e.Email == email && e.Id != excludeId.Value);
        }
        return await _context.Employees.AnyAsync(e => e.Email == email);
    }
}
