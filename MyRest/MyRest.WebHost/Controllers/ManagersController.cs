using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using MyRest.Application;

namespace MyRest.WebHost.Controllers;

[ApiController]
[Route("api/managers")]
public class ManagersController(PeopleService service) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ManagerResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(CreateManagerRequest request, CancellationToken ct)
    {
        var response = await service.CreateManagerAsync(
            request.FirstName, request.LastName, request.Phone, ct);

        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpPost("{managerId:guid}/employees")]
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

public record CreateManagerRequest(
    [Required, StringLength(50, MinimumLength = 2)] string FirstName,
    [Required, StringLength(50, MinimumLength = 2)] string LastName,
    [Required, StringLength(15, MinimumLength = 7)] string Phone);

public record HireEmployeeRequest(
    [Required, StringLength(50, MinimumLength = 2)] string FirstName,
    [Required, StringLength(50, MinimumLength = 2)] string LastName,
    [Required, StringLength(15, MinimumLength = 7)] string Phone);