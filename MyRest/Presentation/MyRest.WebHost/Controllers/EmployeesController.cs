using Microsoft.AspNetCore.Mvc;
using MyRest.Application.Services.Abstractions;
using MyRest.WebHost.Mapping;
using MyRest.WebHost.Responses.Employees;

namespace MyRest.WebHost.Controllers;

[ApiController]
[Route("api/employees")]
public class EmployeesController(IPeopleService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(EmployeeResponse[]), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var employees = await service.GetEmployeesAsync(ct);
        return Ok(employees.Select(employee => employee.ToResponse()).ToArray());
    }

    [HttpGet("{employeeId:guid}")]
    [ProducesResponseType(typeof(EmployeeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid employeeId, CancellationToken ct)
    {
        var result = await service.GetEmployeeAsync(employeeId, ct);
        return result.ToActionResult(value => Ok(value.ToResponse()));
    }
}