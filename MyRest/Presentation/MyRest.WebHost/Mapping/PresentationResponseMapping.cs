using MyRest.WebHost.Responses.Managers;
using MyRest.WebHost.Responses.Shifts;
using MyRest.WebHost.Responses.Vacations;
using AppManagers = MyRest.Application.Models.Managers;
using AppShifts = MyRest.Application.Models.Shifts;
using AppVacations = MyRest.Application.Models.Vacations;

namespace MyRest.WebHost.Mapping;

public static class PresentationResponseMapping
{
    public static ManagerResponse ToResponse(this AppManagers.ManagerResponse model) =>
        new(model.Id, model.FirstName, model.LastName);

    public static ShiftResponse ToResponse(this AppShifts.ShiftResponse model) =>
        new(model.Id, model.ManagerId, model.ShiftDate, model.DurationHours);

    public static AssignmentResponse ToResponse(this AppShifts.AssignmentResponse model) =>
        new(model.AssignmentId, model.ShiftId, model.EmployeeId, model.Status);

    public static EmployeeShiftResponse ToResponse(this AppShifts.EmployeeShiftResponse model) =>
        new(model.AssignmentId, model.ShiftId, model.ShiftDate, model.DurationHours, model.Status);

    public static ShiftColleagueResponse ToResponse(this AppShifts.ShiftColleagueResponse model) =>
        new(model.Id, model.FirstName, model.LastName);

    public static CreatedVacationResponse ToResponse(this AppVacations.CreatedVacationResponse model) =>
        new(model.Id, model.EmployeeId, model.StartDate, model.EndDate, model.Status);

    public static VacationDecisionResponse ToResponse(this AppVacations.VacationDecisionResponse model) =>
        new(model.Id, model.EmployeeId, model.StartDate, model.EndDate, model.Status, model.LastVacationDate);

    public static ManagerVacationResponse ToResponse(this AppVacations.ManagerVacationItem model) =>
        new(model.Id, model.EmployeeId, model.FirstName, model.LastName,
            model.StartDate, model.EndDate, model.Status);
}