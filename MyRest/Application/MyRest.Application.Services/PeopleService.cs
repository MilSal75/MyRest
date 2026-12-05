using MyRest.Application.Models.Employees;
using MyRest.Application.Models.Managers;
using MyRest.Application.Models.Results;
using MyRest.Application.Services.Abstractions;
using MyRest.Domain.Entities;
using MyRest.Domain.Repositories.Abstractions;
using MyRest.Domain.ValueObjects;
using MyRest.Domain.ValueObjects.Validators;
using static MyRest.Application.Models.Results.OperationError;

namespace MyRest.Application.Services;

public class PeopleService(
    IManagerRepository managers, IEmployeeRepository employees, IWorkflowStore store) : IPeopleService
{
    public async Task<EmployeeResponse[]> GetEmployeesAsync(CancellationToken ct)
    {
        var items = await employees.GetAllAsync(ct);
        return items.Select(ToResponse).ToArray();
    }

    public async Task<OperationResult<EmployeeResponse>> GetEmployeeAsync(Guid employeeId, CancellationToken ct)
    {
        var employee = await employees.GetByIdAsync(employeeId, ct);
        if (employee is null)
            return OperationResult<EmployeeResponse>.Failure(NotFound, "Сотрудник не найден.");

        return OperationResult<EmployeeResponse>.Success(ToResponse(employee));
    }

    public async Task<OperationResult<ManagerResponse>> CreateManagerAsync(
        string firstName, string lastName, string phone, CancellationToken ct)
    {
        if (!IsValidPersonData(firstName, lastName, phone))
            return OperationResult<ManagerResponse>.Failure(BadRequest, "Проверьте имя, фамилию и телефон.");

        var manager = new Manager(new PersonName(firstName), new PersonName(lastName), new PhoneNumber(phone));
        await managers.AddAsync(manager, ct);

        return OperationResult<ManagerResponse>.Success(
            new ManagerResponse(manager.Id, manager.FirstName.Value, manager.LastName.Value));
    }

    public async Task<OperationResult<EmployeeResponse>> HireAsync(
        Guid managerId, string firstName, string lastName, string phone, CancellationToken ct)
    {
        var manager = await managers.GetByIdAsync(managerId, ct);
        if (manager is null)
            return OperationResult<EmployeeResponse>.Failure(NotFound, "Менеджер не найден.");

        if (!IsValidPersonData(firstName, lastName, phone))
            return OperationResult<EmployeeResponse>.Failure(BadRequest, "Проверьте имя, фамилию и телефон.");

        var employee = manager.HireEmployee(new PersonName(firstName), new PersonName(lastName), new PhoneNumber(phone));
        await employees.AddAsync(employee, ct);
        return OperationResult<EmployeeResponse>.Success(ToResponse(employee));
    }

    public Task<OperationResult<EmployeeResponse>> FireAsync(Guid managerId, Guid employeeId, CancellationToken ct)
    {
        return store.WriteAsync(async () =>
        {
            var manager = await managers.GetByIdAsync(managerId, ct);
            if (manager is null)
                return OperationResult<EmployeeResponse>.Failure(NotFound, "Менеджер не найден.");

            var employee = await employees.GetByIdAsync(employeeId, ct);
            if (employee is null)
                return OperationResult<EmployeeResponse>.Failure(NotFound, "Сотрудник не найден.");

            if (employee.ManagerId != managerId)
                return OperationResult<EmployeeResponse>.Failure(Forbidden,
                    $"Сотрудник {employee.FirstName.Value} не принадлежит менеджеру {manager.FirstName.Value}");

            if (!manager.FireEmployee(employee))
                return OperationResult<EmployeeResponse>.Failure(Conflict, "Сотрудник уже уволен.");

            return OperationResult<EmployeeResponse>.Success(ToResponse(employee));
        }, ct);
    }

    private static bool IsValidPersonData(string firstName, string lastName, string phone)
    {
        return IsValidText(firstName, PersonNameValidator.MIN_LENGTH, PersonNameValidator.MAX_LENGTH)
            && IsValidText(lastName, PersonNameValidator.MIN_LENGTH, PersonNameValidator.MAX_LENGTH)
            && IsValidText(phone, PhoneNumberValidator.MIN_LENGTH, PhoneNumberValidator.MAX_LENGTH);
    }

    private static bool IsValidText(string value, int minLength, int maxLength) =>
        !string.IsNullOrWhiteSpace(value) && value.Length >= minLength && value.Length <= maxLength;

    private static EmployeeResponse ToResponse(Employee employee) =>
        new(employee.Id, employee.FirstName.Value, employee.LastName.Value,
            employee.ManagerId, employee.Status.ToString());
}