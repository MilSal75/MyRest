using FluentValidation;
using Microsoft.EntityFrameworkCore;
using MyRest.Domain.Repositories.Abstractions;
using MyRest.Domain.ValueObjects.Base;
using MyRest.Infrastructure.EntityFramework;
using MyRest.Infrastructure.EntityFramework.RepositoriesEF;
using MyRest.WebHost.Requests.Vacations;
using MyRest.WebHost.Validators.Vacations;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IManagerRepository, ManagerRepository>();

builder.Services.AddScoped<FluentValidation.IValidator<CreateVacationRequest>, CreateVacationRequestValidator>();
builder.Services.AddScoped<FluentValidation.IValidator<VacationDecisionRequest>, VacationDecisionRequestValidator>();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
