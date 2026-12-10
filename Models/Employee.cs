using Microsoft.EntityFrameworkCore;

namespace EmpleadosApi.Models;

public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    [Precision(18, 2)]
    public decimal Salary { get; set; }

    public int DepartmentId { get; set; }

    public Department? Department { get; set; }
}