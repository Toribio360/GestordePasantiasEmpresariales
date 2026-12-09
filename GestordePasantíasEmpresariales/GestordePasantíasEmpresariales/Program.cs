using GestordePasantiasEmpresariales.Domain.Repository;
using GestordePasantiasEmpresariales.Infrastructure.Context;
using GestordePasantiasEmpresariales.Infrastructure.Repositories;
using GestordePasantiasEmpresariales.Application.Contract;
using GestordePasantiasEmpresariales.Application.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Base de datos
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Repositorios
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IInternshipRepository, InternshipRepository>();
builder.Services.AddScoped<ISupervisorRepository, SupervisorRepository>();

// Servicios
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<IInternshipService, InternshipService>();
builder.Services.AddScoped<ISupervisorService, SupervisorService>();

// Configuracion CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor", policy =>
    {
        policy.WithOrigins(
            "https://localhost:7287",
            "http://localhost:5274"
        )
        .AllowAnyHeader()
        .AllowAnyMethod();
    });
});

// Controladores y Swagger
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

app.UseRouting();

app.UseCors("AllowBlazor");

app.UseAuthorization();

app.MapControllers();

app.Run();
