using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using MyRest.Application;
using MyRest.Domain.Exceptions;
using MyRest.Domain.Repositories.Abstractions;
using MyRest.Infrastructure.EntityFramework;
using MyRest.Infrastructure.EntityFramework.RepositoriesEF;
using MyRest.WebHost.Requests.Vacations;
using MyRest.WebHost.Validators.Vacations;
using MyRest.WebHost.Requests.Employees;
using MyRest.WebHost.Requests.Managers;
using MyRest.WebHost.Requests.Shifts;
using MyRest.WebHost.Validators.Employees;
using MyRest.WebHost.Validators.Managers;
using MyRest.WebHost.Validators.Shifts;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IManagerRepository, ManagerRepository>();
builder.Services.AddScoped<IVacationReadRepository, VacationReadRepository>();
builder.Services.AddScoped<IWorkflowStore, WorkflowStore>();

builder.Services.AddScoped<ManagerVacationsService>();
builder.Services.AddScoped<PeopleService>();
builder.Services.AddScoped<EmployeeVacationsService>();
builder.Services.AddScoped<ShiftsService>();

builder.Services.AddScoped<FluentValidation.IValidator<CreateVacationRequest>, CreateVacationRequestValidator>();
builder.Services.AddScoped<FluentValidation.IValidator<VacationDecisionRequest>, VacationDecisionRequestValidator>();
builder.Services.AddScoped<FluentValidation.IValidator<CreateManagerRequest>, CreateManagerRequestValidator>();
builder.Services.AddScoped<FluentValidation.IValidator<HireEmployeeRequest>, HireEmployeeRequestValidator>();
builder.Services.AddScoped<FluentValidation.IValidator<CreateShiftRequest>, CreateShiftRequestValidator>();
builder.Services.AddControllers(options => options.Filters.Add<WorkflowErrorFilter>());
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();

public class WorkflowErrorFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var statusCode = context.Exception switch
        {
            EmployeeNotBelongManagerException => StatusCodes.Status403Forbidden,
            WorkflowException { Error: WorkflowError.BadRequest } => StatusCodes.Status400BadRequest,
            WorkflowException { Error: WorkflowError.Forbidden } => StatusCodes.Status403Forbidden,
            WorkflowException { Error: WorkflowError.NotFound } => StatusCodes.Status404NotFound,
            WorkflowException { Error: WorkflowError.Conflict } => StatusCodes.Status409Conflict,
            _ => 0
        };

        if (statusCode == 0)
            return;

        context.Result = new ObjectResult(context.Exception.Message) { StatusCode = statusCode };
        context.ExceptionHandled = true;
    }
}