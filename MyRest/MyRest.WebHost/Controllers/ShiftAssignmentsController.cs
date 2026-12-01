using Microsoft.AspNetCore.Mvc;
using MyRest.Application;

namespace MyRest.WebHost.Controllers;

[ApiController]
[Route("api")]
public class ShiftAssignmentsController(ShiftsService service) : ControllerBase
{
    [HttpPost("managers/{managerId:guid}/shifts/{shiftId:guid}/employees/{employeeId:guid}")]
    [ProducesResponseType(typeof(AssignmentResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Assign(
        Guid managerId, Guid shiftId, Guid employeeId, CancellationToken ct)
    {
        var response = await service.AssignAsync(managerId, shiftId, employeeId, ct);
        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpGet("employees/{employeeId:guid}/shifts")]
    [ProducesResponseType(typeof(EmployeeShiftResponse[]), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetEmployeeShifts(Guid employeeId, CancellationToken ct)
    {
        return Ok(await service.GetEmployeeShiftsAsync(employeeId, ct));
    }

    [HttpGet("employees/{employeeId:guid}/shifts/{shiftId:guid}/colleagues")]
    [ProducesResponseType(typeof(ShiftColleagueResponse[]), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetColleagues(Guid employeeId, Guid shiftId, CancellationToken ct)
    {
        return Ok(await service.GetColleaguesAsync(employeeId, shiftId, ct));
    }

    [HttpPost("employees/{employeeId:guid}/shifts/{shiftId:guid}/attendance")]
    [ProducesResponseType(typeof(AssignmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> MarkAttendance(Guid employeeId, Guid shiftId, CancellationToken ct)
    {
        return Ok(await service.MarkAttendanceAsync(employeeId, shiftId, ct));
    }
}