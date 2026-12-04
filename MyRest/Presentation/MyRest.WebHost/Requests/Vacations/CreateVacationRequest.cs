using System.Text.Json.Serialization;

namespace MyRest.WebHost.Requests.Vacations;

public record CreateVacationRequest(
    [property: JsonRequired] DateOnly StartDate,
    [property: JsonRequired] DateOnly EndDate);