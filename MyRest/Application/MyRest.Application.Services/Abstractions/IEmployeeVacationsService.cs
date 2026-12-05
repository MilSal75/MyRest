using MyRest.Application.Models.Results;
using MyRest.Application.Models.Vacations;

namespace MyRest.Application.Services.Abstractions;

public interface IEmployeeVacationsService
{
    Task<OperationResult<CreatedVacationResponse>> RequestAsync(
        Guid employeeId, DateOnly startDate, DateOnly endDate, CancellationToken ct);

    Task<OperationResult<VacationDecisionResponse>> ApproveAsync(
        Guid employeeId, Guid vacationId, Guid managerId, CancellationToken ct);

    Task<OperationResult<VacationDecisionResponse>> RejectAsync(
        Guid employeeId, Guid vacationId, Guid managerId, CancellationToken ct);
}