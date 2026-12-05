using Microsoft.AspNetCore.Mvc;
using MyRest.Application.Services.Abstractions;
using MyRest.WebHost.Mapping;
using MyRest.WebHost.Responses.Shifts;

namespace MyRest.WebHost.Controllers;

[ApiController]
[Route("api")]
public class ShiftAssignmentsController(IShiftsService service) : ControllerBase
{
    [HttpPost("managers/{managerId:guid}/shifts/{shiftId:guid}/employees/{employeeId:guid}")]
    [ProducesResponseType(typeof(AssignmentResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Assign(
        Guid managerId, Guid shiftId, Guid employeeId, CancellationToken ct)
    {
        var result = await service.AssignAsync(managerId, shiftId, employeeId, ct);
        return result.ToActionResult(value => StatusCode(StatusCodes.Status201Created, value.ToResponse()));
    }

    [HttpGet("employees/{employeeId:guid}/shifts")]
    [ProducesResponseType(typeof(EmployeeShiftResponse[]), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetEmployeeShifts(Guid employeeId, CancellationToken ct)
    {
        var result = await service.GetEmployeeShiftsAsync(employeeId, ct);
        return result.ToActionResult(value => Ok(value.Select(item => item.ToResponse()).ToArray()));
    }

    [HttpGet("employees/{employeeId:guid}/shifts/{shiftId:guid}/colleagues")]
    [ProducesResponseType(typeof(ShiftColleagueResponse[]), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetColleagues(Guid employeeId, Guid shiftId, CancellationToken ct)
    {
        var result = await service.GetColleaguesAsync(employeeId, shiftId, ct);
        return result.ToActionResult(value => Ok(value.Select(item => item.ToResponse()).ToArray()));
    }

    [HttpPost("employees/{employeeId:guid}/shifts/{shiftId:guid}/attendance")]
    [ProducesResponseType(typeof(AssignmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> MarkAttendance(Guid employeeId, Guid shiftId, CancellationToken ct)
    {
        var result = await service.MarkAttendanceAsync(employeeId, shiftId, ct);
        return result.ToActionResult(value => Ok(value.ToResponse()));
    }
}