namespace MyRest.Application.Models.Shifts;

public record AssignmentResponse(Guid AssignmentId, Guid ShiftId, Guid EmployeeId, string Status);