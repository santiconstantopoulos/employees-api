using EmpleadosApi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using EmpleadosApi.Dtos;

namespace EmpleadosApi.Interfaces;

public interface IEmployeeService
{
    Task<IEnumerable<EmployeeDto>> GetAllEmployees();

    Task<EmployeeDto?> GetEmployeeById(int id);

    Task AddEmployee(Employee employee);
}