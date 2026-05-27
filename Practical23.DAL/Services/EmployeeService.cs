namespace Practical23.DAL.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _empRepo;
    private readonly IMapper _mapper;
    
    public EmployeeService(IEmployeeRepository empRepo, IMapper mapper)
    {
        _empRepo = empRepo;
        _mapper = mapper;
    }
    public async Task<List<EmployeeResDto>> GetEmployeesAsync(int? id)
    {
        if (!id.HasValue)
        {
            var emps = await _empRepo.GetAllAsync();

            return emps.Where(x => x.Status).Select(x => _mapper.Map<EmployeeResDto>(x)).ToList();
        }
        var emp = await _empRepo.GetByIdAsync(id.Value);

        if(emp == null || !emp.Status)
        {
            return [];
        }

        return [_mapper.Map<EmployeeResDto>(emp)];
    }

    public async Task<EmployeeResDto> CreateEmployee(CreateEmployeeDto e)
    {
        var emp = _mapper.Map<Employee>(e);

        await _empRepo.CreateAsync(emp);

        return _mapper.Map<EmployeeResDto>(emp);
    }

    public async Task<EmployeeResDto> UpdateEmployee(UpdateEmployeeDto e)
    {
        var emp = await _empRepo.GetByIdAsync(e.Id);

        if (emp == null || !emp.Status)
        {
            throw new KeyNotFoundException();
        }

        _mapper.Map(e, emp);

        await _empRepo.UpdateAsync(emp);

        return _mapper.Map<EmployeeResDto>(emp);
    }

    public async Task<bool> DeleteEmployee(int id)
    {
        var emp = await _empRepo.GetByIdAsync(id);
        if (emp == null || !emp.Status)
        {
            return false;
        }
        emp.Status = false;
        await _empRepo.UpdateAsync(emp);
        return true;
    }
}