using EmpleadosApi.Models;
using System.Collections.Generic;
using EmpleadosApi.Repository;
using EmpleadosApi.Interfaces;
using EmpleadosApi.Dtos;

namespace EmpleadosApi.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;

    public EmployeeService(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<IEnumerable<EmployeeDto>> GetAllEmployees()
    {
        return await _employeeRepository.GetAllAsync();
    }

    public async Task<EmployeeDto?> GetEmployeeById(int id)
    {
        return await _employeeRepository.GetByIdAsync(id);
    }

    public async Task AddEmployee(Employee employee)
    {
        await _employeeRepository.AddAsync(employee);
    }
    
}