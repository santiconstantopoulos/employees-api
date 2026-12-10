

using EmpleadosApi.Dtos;
using EmpleadosApi.Models;
using EmpleadosApi.Services;
using EmpleadosApi.Interfaces;
using Microsoft.AspNetCore.Mvc;


namespace EmpleadosApi.Controllers; 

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
    public async Task<IEnumerable<EmployeeDto>> GetAllEmployees()
    {
        return await _employeeService.GetAllEmployees();
    }

    [HttpPost]
    public async Task<IActionResult> AddEmployee(Employee employee)
    {
        await _employeeService.AddEmployee(employee);
        
        return Ok();
    }
}
