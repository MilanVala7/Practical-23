namespace Practical23.DAL.Services;

public interface IEmployeeService
{
    Task<List<EmployeeResDto>> GetEmployeesAsync(int? id);
    Task<EmployeeResDto> CreateEmployee(CreateEmployeeDto e);
    Task<EmployeeResDto> UpdateEmployee(UpdateEmployeeDto e);
    Task<bool> DeleteEmployee(int id);
}