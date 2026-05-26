namespace Practical23.Domain.DTOs;

public class EmployeeResDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public Department DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public string EmailId { get; set; } = string.Empty;
    public DateTime JoiningDate { get; set; }
    public bool Status { get; set; }
}