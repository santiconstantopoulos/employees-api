using EmpleadosApi.Models;
using System.Collections.Generic;
using EmpleadosApi.Dtos;

namespace EmpleadosApi.Interfaces;

public interface IEmployeeService
{
    Task<IEnumerable<EmployeeDto>> GetAllEmployees();

    Task AddEmployee(Employee employee);
}