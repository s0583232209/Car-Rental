using Scalar.AspNetCore;
using DAL.Data;
using DAL.Entities;
using DAL.Interfaces;
using DAL.Repositories;
using Microsoft.EntityFrameworkCore;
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
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();
builder.Services.AddControllers();

// Repositories
builder.Services.AddScoped<IRepository<Customer>, CustomerRepository>();
builder.Services.AddScoped<IService<VehicleResponseDTO, VehicleRequestDTO>, VehiclesService>();
builder.Services.AddScoped<IRepository<Rental>, RentalRepository>();
builder.Services.AddScoped<IRepository<Payment>, PaymentRepository>();

// Services
builder.Services.AddScoped<IService<CustomerDTO>, CustomerService>();
builder.Services.AddScoped<IService<VehicleResponseDTO, VehicleRequestDTO>, VehiclesService>();
builder.Services.AddScoped<IService<RentalDTO>, RentalService>();
builder.Services.AddScoped<IService<PaymentDTO>, PaymentService>();

var app = builder.Build();

if (app.Environment.IsDevelopment()||true)
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseAuthorization();
app.MapControllers();
app.Run();