namespace Practical23.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeService _empService;

    public EmployeeController(IEmployeeService s)
    {
        _empService = s;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateEmployeeDto e)
    {
        return Ok(await _empService.CreateEmployee(e));
    }

    [HttpGet]
    public async Task<IActionResult> Get(int? id)
    {
        return Ok(await _empService.GetEmployeesAsync(id));
    }

    [HttpPut]
    public async Task<IActionResult> Update(UpdateEmployeeDto e)
    {
        return Ok(await _empService.UpdateEmployee(e));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var res =await _empService.DeleteEmployee(id);
        return Ok(res);
    }
}