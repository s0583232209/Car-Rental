using Car_Rental.Handllers;
using DAL.Data;
using DAL.Entities;
using DAL.Interfaces;
using DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Services.Classes;
using Services.DTOs;
using Services.Interfaces;
using Services.Mapping;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// DB
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString,
        new MySqlServerVersion(new Version(8, 0, 0))));

// AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// API
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();
builder.Services.AddControllers();

// Repositories
builder.Services.AddScoped<IRepository<Customer>, CustomerRepository>();
builder.Services.AddScoped<IRepository<Vehicle>, VehicleRepository>();
builder.Services.AddScoped<IRepository<Rental>, RentalRepository>();
builder.Services.AddScoped<IRepository<Payment>, PaymentRepository>();

// Services
builder.Services.AddScoped<IService<CustomerDTO>, CustomerService>();
builder.Services.AddScoped<IService<VehicleResponseDTO, VehicleRequestDTO>, VehiclesService>();
builder.Services.AddScoped<IRentalService, RentalService>();
builder.Services.AddScoped<IService<PaymentDTO>, PaymentService>();

var app = builder.Build();
app.UseExceptionHandler();
if (app.Environment.IsDevelopment()||true)
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseAuthorization();
app.MapControllers();
app.Run();