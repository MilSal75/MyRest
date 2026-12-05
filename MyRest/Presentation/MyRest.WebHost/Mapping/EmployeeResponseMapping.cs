using MyRest.WebHost.Responses.Employees;
using EmployeeModel = MyRest.Application.Models.Employees.EmployeeResponse;

namespace MyRest.WebHost.Mapping;

public static class EmployeeResponseMapping
{
    public static EmployeeResponse ToResponse(this EmployeeModel model) =>
        new(model.Id, model.FirstName, model.LastName, model.ManagerId, model.Status);
}