using Microsoft.AspNetCore.Mvc;
using MyRest.Application.Models.Employees;
using MyRest.Application.Services.Abstractions;
using MyRest.WebHost.Mapping;

namespace MyRest.WebHost.Controllers;

[ApiController]
[Route("api/employees")]
public class EmployeesController(IPeopleService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(EmployeeResponse[]), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        return Ok(await service.GetEmployeesAsync(ct));
    }

    [HttpGet("{employeeId:guid}")]
    [ProducesResponseType(typeof(EmployeeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid employeeId, CancellationToken ct)
    {
        var result = await service.GetEmployeeAsync(employeeId, ct);
        return result.ToActionResult(value => Ok(value));
    }
}