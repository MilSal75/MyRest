namespace MyRest.Application.Models.Employees;

public record EmployeeResponse(
    Guid Id, string FirstName, string LastName, Guid ManagerId, string Status);