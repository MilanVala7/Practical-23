namespace Practical23.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeService _empService;

    public EmployeeController(IEmployeeService service)
    {
        _empService = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateEmployeeDto dto)
    {
        return Ok(
            await _empService.CreateEmployee(dto));
    }

    [HttpGet]
    public async Task<IActionResult> Get(int? id)
    {
        return Ok(
            await _empService.GetEmployeesAsync(id));
    }

    [HttpPut]
    public async Task<IActionResult> Update(
        UpdateEmployeeDto dto)
    {
        return Ok(
            await _empService.UpdateEmployee(dto));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result =
            await _empService.DeleteEmployee(id);

        return Ok(result);
    }
}