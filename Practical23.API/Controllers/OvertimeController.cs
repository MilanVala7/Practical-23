namespace Practical23.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OvertimeController : ControllerBase
{
    private readonly IEmployeeRepository _empRepo;
    private readonly FactoryOvertimeService _factoryService;
    private readonly AbstractFactoryOvertimeService _abstractFactoryService;

    public OvertimeController(IEmployeeRepository repo)
    {
        _empRepo = repo;
        _factoryService = new FactoryOvertimeService();
        _abstractFactoryService = new AbstractFactoryOvertimeService();
    }


    [HttpPost("factory-method")]
    public async Task<IActionResult> FactoryMethodOvertime(OvertimeReqDto e)
    {
        var emp = await _empRepo.GetByIdAsync(e.EmployeeId);

        if (emp == null || !emp.Status)
        {
            return NotFound(new
            {
                Message = "Employee not found."
            });
        }

        var otPay = _factoryService.Calculate(emp.DepartmentId, e.Hours);

        return Ok(new
        {
            Message = "Factory Pattern Overtime Calculated",
            EmployeeName = emp.Name,
            Department = emp.DepartmentId.ToString(),
            e.Hours,
            OvertimePay = otPay
        });
    }


    [HttpPost("abstract-factory")]
    public async Task<IActionResult> AbstractFactoryOvertime(OvertimeReqDto e)
    {
        var emp = await _empRepo.GetByIdAsync(e.EmployeeId);

        if (emp == null || !emp.Status)
        {
            return NotFound(new
            {
                Message = "Employee not found."
            });
        }

        var otPay = _abstractFactoryService.Calculate(emp.DepartmentId, e.Hours);

        return Ok(new
        {
            Message = "Abstract Factory Pattern Overtime Calculated",
            EmployeeName = emp.Name,
            Department = emp.DepartmentId.ToString(),
            e.Hours,
            OvertimePay = otPay
        });
    }
}