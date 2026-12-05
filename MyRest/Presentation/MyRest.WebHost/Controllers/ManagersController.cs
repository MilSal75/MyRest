using Microsoft.AspNetCore.Mvc;
using MyRest.Application.Services.Abstractions;
using MyRest.WebHost.Filters;
using MyRest.WebHost.Mapping;
using MyRest.WebHost.Requests.Employees;
using MyRest.WebHost.Requests.Managers;
using MyRest.WebHost.Responses.Employees;
using MyRest.WebHost.Responses.Managers;

namespace MyRest.WebHost.Controllers;

[ApiController]
[Route("api/managers")]
public class ManagersController(IPeopleService service) : ControllerBase
{
    [HttpPost]
    [TypeFilter(typeof(RequestValidationFilter<CreateManagerRequest>))]
    [ProducesResponseType(typeof(ManagerResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(CreateManagerRequest request, CancellationToken ct)
    {
        var result = await service.CreateManagerAsync(
            request.FirstName, request.LastName, request.Phone, ct);

        return result.ToActionResult(value => StatusCode(StatusCodes.Status201Created, value.ToResponse()));
    }

    [HttpPost("{managerId:guid}/employees")]
    [TypeFilter(typeof(RequestValidationFilter<HireEmployeeRequest>))]
    [ProducesResponseType(typeof(EmployeeResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> HireEmployee(
        Guid managerId, HireEmployeeRequest request, CancellationToken ct)
    {
        var result = await service.HireAsync(
            managerId, request.FirstName, request.LastName, request.Phone, ct);

        return result.ToActionResult(value => StatusCode(StatusCodes.Status201Created, value.ToResponse()));
    }

    [HttpPost("{managerId:guid}/employees/{employeeId:guid}/fire")]
    [ProducesResponseType(typeof(EmployeeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> FireEmployee(Guid managerId, Guid employeeId, CancellationToken ct)
    {
        var result = await service.FireAsync(managerId, employeeId, ct);
        return result.ToActionResult(value => Ok(value.ToResponse()));
    }
}