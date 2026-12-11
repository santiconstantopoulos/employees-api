using EmpleadosApi.Models;
using EmpleadosApi.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using EmpleadosApi.Interfaces;
using EmpleadosApi.Dtos;

namespace EmpleadosApi.Repository;

public class EmployeeRepository : IEmployeeRepository
{
    
    private readonly AppDbContext _context;

    public EmployeeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<EmployeeDto>> GetAllAsync()
    {
        return await _context.Employees
            .Select(e => new EmployeeDto
            {
                Id = e.Id,
                Name = e.Name,
                Department = e.Department.Name,
                Salary = e.Salary
            })
            .ToListAsync();
    }

    public async Task<EmployeeDto?> GetByIdAsync(int id)
    {
        return await _context.Employees
            .Where(e => e.Id == id)
            .Select(e => new EmployeeDto
            {
                Id = e.Id,
                Name = e.Name,
                Department = e.Department.Name,
                Salary = e.Salary
            })
            .FirstOrDefaultAsync(e => e.Id == id);

    }

    public async Task AddAsync(Employee employee)
    {
        await _context.Employees.AddAsync(employee);
        await _context.SaveChangesAsync();
    }
}