namespace MyRest.Application.Models.Shifts;

public record EmployeeShiftResponse(
    Guid AssignmentId, Guid ShiftId, DateTime ShiftDate, double DurationHours, string Status);