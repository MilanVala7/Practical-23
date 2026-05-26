namespace Practical23.Domain.DTOs;

public class UpdateEmployeeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public Department DepartmentId { get; set; }
    public string EmailId { get; set; } = string.Empty;
}
