using Microsoft.EntityFrameworkCore;
using MyRest.Application.Services;
using MyRest.Application.Services.Abstractions;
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

builder.Services.AddScoped<IManagerVacationsService, ManagerVacationsService>();
builder.Services.AddScoped<IPeopleService, PeopleService>();
builder.Services.AddScoped<IEmployeeVacationsService, EmployeeVacationsService>();
builder.Services.AddScoped<IShiftsService, ShiftsService>();

builder.Services.AddScoped<FluentValidation.IValidator<CreateVacationRequest>, CreateVacationRequestValidator>();
builder.Services.AddScoped<FluentValidation.IValidator<VacationDecisionRequest>, VacationDecisionRequestValidator>();
builder.Services.AddScoped<FluentValidation.IValidator<CreateManagerRequest>, CreateManagerRequestValidator>();
builder.Services.AddScoped<FluentValidation.IValidator<HireEmployeeRequest>, HireEmployeeRequestValidator>();
builder.Services.AddScoped<FluentValidation.IValidator<CreateShiftRequest>, CreateShiftRequestValidator>();

builder.Services.AddControllers();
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