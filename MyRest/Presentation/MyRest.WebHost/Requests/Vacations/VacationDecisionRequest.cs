using System.Text.Json.Serialization;

namespace MyRest.WebHost.Requests.Vacations;

public record VacationDecisionRequest(
    [property: JsonRequired] Guid ManagerId);