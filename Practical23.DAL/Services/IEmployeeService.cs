namespace Practical23.DAL.Services;

public interface IEmployeeService
{
    Task<List<EmpResDto>> GetEmployeesAsync(int? id);
    Task<EmpResDto> CreateEmployee(CreateEmployeeDto e);
    Task<EmpResDto> UpdateEmployee(UpdateEmployeeDto e);
    Task<bool> DeleteEmployee(int id);
}