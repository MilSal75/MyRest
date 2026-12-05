using Microsoft.AspNetCore.Mvc;
using MyRest.Application.Services.Abstractions;
using MyRest.WebHost.Filters;
using MyRest.WebHost.Mapping;
using MyRest.WebHost.Requests.Vacations;
using MyRest.WebHost.Responses.Vacations;

namespace MyRest.WebHost.Controllers;

[ApiController]
[Route("api/employees/{employeeId:guid}/vacations")]
public class EmployeeVacationsController(IEmployeeVacationsService service) : ControllerBase
{
    [HttpPost]
    [TypeFilter(typeof(RequestValidationFilter<CreateVacationRequest>))]
    [ProducesResponseType(typeof(CreatedVacationResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RequestVacation(
        Guid employeeId, CreateVacationRequest request, CancellationToken ct)
    {
        var result = await service.RequestAsync(employeeId, request.StartDate, request.EndDate, ct);
        return result.ToActionResult(value => StatusCode(StatusCodes.Status201Created, value.ToResponse()));
    }

    [HttpPost("{vacationId:guid}/approve")]
    [TypeFilter(typeof(RequestValidationFilter<VacationDecisionRequest>))]
    [ProducesResponseType(typeof(VacationDecisionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ApproveVacation(
        Guid employeeId, Guid vacationId, VacationDecisionRequest request, CancellationToken ct)
    {
        var result = await service.ApproveAsync(employeeId, vacationId, request.ManagerId, ct);
        return result.ToActionResult(value => Ok(value.ToResponse()));
    }

    [HttpPost("{vacationId:guid}/reject")]
    [TypeFilter(typeof(RequestValidationFilter<VacationDecisionRequest>))]
    [ProducesResponseType(typeof(VacationDecisionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RejectVacation(
        Guid employeeId, Guid vacationId, VacationDecisionRequest request, CancellationToken ct)
    {
        var result = await service.RejectAsync(employeeId, vacationId, request.ManagerId, ct);
        return result.ToActionResult(value => Ok(value.ToResponse()));
    }
}