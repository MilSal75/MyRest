//создать менеджера и нанять/уволить сотрудника
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using MyRest.Domain.Entities;
using MyRest.Domain.Exceptions;
using MyRest.Domain.Repositories.Abstractions;
using MyRest.Domain.ValueObjects;

namespace MyRest.WebHost.Controllers;

[ApiController]
[Route("api/managers")]
public class ManagersController : ControllerBase
{
    private readonly IManagerRepository _managerRepository;
    private readonly IEmployeeRepository _employeeRepository;

    public ManagersController(
        IManagerRepository managerRepository,
        IEmployeeRepository employeeRepository)
    {
        _managerRepository = managerRepository;
        _employeeRepository = employeeRepository;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ManagerResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        CreateManagerRequest request,
        CancellationToken cancellationToken)
    {
        var manager = new Manager(
            new PersonName(request.FirstName),
            new PersonName(request.LastName),
            new PhoneNumber(request.Phone));

        await _managerRepository.AddAsync(manager, cancellationToken);

        return StatusCode(
            StatusCodes.Status201Created,
            new ManagerResponse(
                manager.Id,
                manager.FirstName.Value,
                manager.LastName.Value));
    }

    [HttpPost("{managerId:guid}/employees")]
    [ProducesResponseType(typeof(EmployeeResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> HireEmployee(
        Guid managerId,
        HireEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var manager = await _managerRepository.GetByIdAsync(
            managerId, cancellationToken);

        if (manager is null)
        {
            return NotFound("Менеджер с таким идентификатором не найден.");
        }

        var employee = manager.HireEmployee(
            new PersonName(request.FirstName),
            new PersonName(request.LastName),
            new PhoneNumber(request.Phone));

        await _employeeRepository.AddAsync(employee, cancellationToken);

        return StatusCode(
            StatusCodes.Status201Created,
            new EmployeeResponse(
                employee.Id,
                employee.FirstName.Value,
                employee.LastName.Value,
                employee.ManagerId,
                employee.Status.ToString()));
    }

    [HttpPost("{managerId:guid}/employees/{employeeId:guid}/fire")]
    [ProducesResponseType(typeof(EmployeeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> FireEmployee(
        Guid managerId,
        Guid employeeId,
        CancellationToken cancellationToken)
    {
        var manager = await _managerRepository.GetByIdAsync(
            managerId, cancellationToken);

        if (manager is null)
        {
            return NotFound("Менеджер с таким идентификатором не найден.");
        }

        var employee = await _employeeRepository.GetByIdAsync(
            employeeId, cancellationToken);

        if (employee is null)
        {
            return NotFound("Сотрудник с таким идентификатором не найден.");
        }

        try
        {
            var fired = manager.FireEmployee(employee);

            if (!fired)
            {
                return Conflict("Сотрудник уже уволен.");
            }
        }
        catch (EmployeeNotBelongManagerException exception)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                exception.Message);
        }

        await _employeeRepository.UpdateAsync(employee, cancellationToken);

        return Ok(new EmployeeResponse(
            employee.Id,
            employee.FirstName.Value,
            employee.LastName.Value,
            employee.ManagerId,
            employee.Status.ToString()));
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

public record ManagerResponse(
    Guid Id,
    string FirstName,
    string LastName);
