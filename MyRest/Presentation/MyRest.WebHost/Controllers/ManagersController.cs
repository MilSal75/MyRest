using MyRest.WebHost.Filters;
using MyRest.WebHost.Requests.Managers;
using MyRest.WebHost.Requests.Employees;
using Microsoft.AspNetCore.Mvc;
using MyRest.Application;

namespace MyRest.WebHost.Controllers;

[ApiController]
[Route("api/managers")]
public class ManagersController(PeopleService service) : ControllerBase
{
    [HttpPost]
    [TypeFilter(typeof(RequestValidationFilter<CreateManagerRequest>))]
    [ProducesResponseType(typeof(ManagerResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(CreateManagerRequest request, CancellationToken ct)
    {
        var response = await service.CreateManagerAsync(
            request.FirstName, request.LastName, request.Phone, ct);

        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpPost("{managerId:guid}/employees")]
    [TypeFilter(typeof(RequestValidationFilter<HireEmployeeRequest>))]
    [ProducesResponseType(typeof(EmployeeResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> HireEmployee(
        Guid managerId, HireEmployeeRequest request, CancellationToken ct)
    {
        var response = await service.HireAsync(
            managerId, request.FirstName, request.LastName, request.Phone, ct);

        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpPost("{managerId:guid}/employees/{employeeId:guid}/fire")]
    [ProducesResponseType(typeof(EmployeeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> FireEmployee(Guid managerId, Guid employeeId, CancellationToken ct)
    {
        return Ok(await service.FireAsync(managerId, employeeId, ct));
    }
}

