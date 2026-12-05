using MyRest.Application.Models.Results;
using MyRest.Application.Models.Vacations;
using MyRest.Application.Services.Abstractions;
using MyRest.Domain.Enums;
using MyRest.Domain.Repositories.Abstractions;

namespace MyRest.Application.Services;

public class EmployeeVacationsService(IManagerRepository managers, IWorkflowStore store)
    : IEmployeeVacationsService
{
    public Task<OperationResult<CreatedVacationResponse>> RequestAsync(
        Guid employeeId, DateOnly startDate, DateOnly endDate, CancellationToken ct)
    {
        return store.WriteAsync(async () =>
        {
            var employee = await store.FindEmployeeWithVacationsAsync(employeeId, ct);

            if (employee is null)
                return OperationResult<CreatedVacationResponse>.Failure(
                    OperationError.NotFound, "Сотрудник не найден.");

            if (employee.Status == EmployeeStatus.Fired)
                return OperationResult<CreatedVacationResponse>.Failure(
                    OperationError.Conflict, "Уволенный сотрудник не может запрашивать отпуск.");

            if (startDate > endDate)
                return OperationResult<CreatedVacationResponse>.Failure(
                    OperationError.BadRequest, "Дата начала отпуска не может быть позже даты окончания.");

            if (employee.LastVacationDate is DateOnly lastVacationDate &&
                startDate.DayNumber - lastVacationDate.DayNumber < 180)
                return OperationResult<CreatedVacationResponse>.Failure(
                    OperationError.Conflict, "Запрашивать отпуск можно не чаще 1 раза в 6 месяцев.");

            if (employee.Vacations.Any(vacation => vacation.Status == VacationStatus.Requested))
                return OperationResult<CreatedVacationResponse>.Failure(
                    OperationError.Conflict, "У вас уже есть ожидающая рассмотрения заявка на отпуск.");

            if (endDate.DayNumber - startDate.DayNumber > 28)
                return OperationResult<CreatedVacationResponse>.Failure(
                    OperationError.BadRequest, "Отпуск не может длиться больше 28 дней.");

            var vacation = employee.RequestVacation(startDate, endDate);
            store.AddVacation(vacation);

            var response = new CreatedVacationResponse(
                vacation.Id, employeeId, vacation.StartDate, vacation.EndDate, vacation.Status.ToString());
            return OperationResult<CreatedVacationResponse>.Success(response);
        }, ct);
    }

    public Task<OperationResult<VacationDecisionResponse>> ApproveAsync(
        Guid employeeId, Guid vacationId, Guid managerId, CancellationToken ct)
    {
        return ReviewAsync(employeeId, vacationId, managerId, approve: true, ct: ct);
    }

    public Task<OperationResult<VacationDecisionResponse>> RejectAsync(
        Guid employeeId, Guid vacationId, Guid managerId, CancellationToken ct)
    {
        return ReviewAsync(employeeId, vacationId, managerId, approve: false, ct: ct);
    }

    private Task<OperationResult<VacationDecisionResponse>> ReviewAsync(
        Guid employeeId, Guid vacationId, Guid managerId, bool approve, CancellationToken ct)
    {
        return store.WriteAsync(async () =>
        {
            var vacation = await store.FindVacationAsync(employeeId, vacationId, ct);

            if (vacation is null)
                return OperationResult<VacationDecisionResponse>.Failure(
                    OperationError.NotFound, "Заявка этого сотрудника не найдена.");

            var manager = await managers.GetByIdAsync(managerId, ct);

            if (manager is null)
                return OperationResult<VacationDecisionResponse>.Failure(
                    OperationError.NotFound, "Менеджер не найден.");

            var employee = vacation.Employee;
            if (employee.ManagerId != manager.Id)
                return OperationResult<VacationDecisionResponse>.Failure(OperationError.Forbidden,
                    $"Сотрудник {employee.FirstName.Value} не принадлежит менеджеру {manager.FirstName.Value}");

            if (approve && employee.LastVacationDate is DateOnly lastVacationDate &&
                vacation.StartDate.DayNumber - lastVacationDate.DayNumber < 180)
                return OperationResult<VacationDecisionResponse>.Failure(
                    OperationError.Conflict, "Сотрудник может брать отпуск не чаще 1 раза в 6 месяцев.");

            if (vacation.Status != VacationStatus.Requested)
            {
                var message = approve
                    ? "Можно одобрить только заявку в статусе Requested."
                    : "Можно отклонить только заявку в статусе Requested.";
                return OperationResult<VacationDecisionResponse>.Failure(OperationError.Conflict, message);
            }

            if (approve)
                manager.ApproveVacation(employee, vacation);
            else
                manager.RejectVacation(employee, vacation);

            var response = new VacationDecisionResponse(vacation.Id, employeeId, vacation.StartDate,
                vacation.EndDate, vacation.Status.ToString(), employee.LastVacationDate);
            return OperationResult<VacationDecisionResponse>.Success(response);
        }, ct);
    }
}