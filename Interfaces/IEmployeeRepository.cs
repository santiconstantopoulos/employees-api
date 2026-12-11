using EmpleadosApi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using EmpleadosApi.Dtos;

namespace EmpleadosApi.Interfaces;

public interface IEmployeeRepository
{
    Task<IEnumerable<EmployeeDto>> GetAllAsync();

    Task<EmployeeDto?> GetByIdAsync(int id);

    Task AddAsync(Employee employee);
}