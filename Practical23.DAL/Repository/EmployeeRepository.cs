namespace Practical23.DAL.Repository;

public class EmployeeRepository(AppDbContext context) : GenericRepository<Employee>(context), IEmployeeRepository
{
}