//получить список сотрудников или найти отдельного сотрудника по идентификатору
using Microsoft.AspNetCore.Mvc;
using MyRest.Domain.Entities;
using MyRest.Domain.Repositories.Abstractions;

namespace MyRest.WebHost.Controllers;

[ApiController]
[Route("api/employees")]
public class EmployeesController(IEmployeeRepository employeeRepository) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(EmployeeResponse[]), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var employees = await employeeRepository.GetAllAsync(cancellationToken);
        return Ok(employees.Select(ToResponse).ToArray());
    }

    [HttpGet("{employeeId:guid}")]
    [ProducesResponseType(typeof(EmployeeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
        Guid employeeId,
        CancellationToken cancellationToken)
    {
        var employee = await employeeRepository.GetByIdAsync(
            employeeId, cancellationToken);

        if (employee is null)
        {
            return NotFound("Сотрудник с таким идентификатором не найден.");
        }

        return Ok(ToResponse(employee));
    }

    private static EmployeeResponse ToResponse(Employee employee)
    {
        return new EmployeeResponse(
            employee.Id,
            employee.FirstName.Value,
            employee.LastName.Value,
            employee.ManagerId,
            employee.Status.ToString());
    }
}

public record EmployeeResponse(
    Guid Id,
    string FirstName,
    string LastName,
    Guid ManagerId,
    string Status);