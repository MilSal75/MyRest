namespace MyRest.WebHost.Responses.Employees;

public record EmployeeResponse(
    Guid Id, string FirstName, string LastName, Guid ManagerId, string Status);