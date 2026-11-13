

using GestordePasantiasEmpresariales.Domain.Repository;
using GestordePasantiasEmpresariales.Infrastructure.Context;
using GestordePasantiasEmpresariales.Infrastructure.Repositories;
using GestordePasantiasEmpresariales.Application.Contract;
using GestordePasantiasEmpresariales.Application.Services;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Configurar el contexto de Infrastructure
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Registrar repositorios
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IInternshipRepository, InternshipRepository>();
builder.Services.AddScoped<ISupervisorRepository, SupervisorRepository>();

// Registrar servicios de Application
builder.Services.AddScoped<IStudentService, StudentService>();

builder.Services.AddScoped<IInternshipService, InternshipService>();
builder.Services.AddScoped<ISupervisorService, SupervisorService>();

// Configuración de controladores y Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
