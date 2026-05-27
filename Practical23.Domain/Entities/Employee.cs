namespace Practical23.Domain.Entities;

public class Employee
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Salary { get; set; }

    public Department DepartmentId { get; set; }

    public string EmailId { get; set; } = string.Empty;

    public DateTime JoiningDate { get; set; } = DateTime.Now;

    public bool Status { get; set; } = true;
}