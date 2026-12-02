using Car_Rental.Handllers;
using Infrastructure.Extensions;
using Scalar.AspNetCore;
using Services.Classes;
using Services.DTOs;
using Services.Interfaces;
using Services.Mapping;
using Services.Settings;

var builder = WebApplication.CreateBuilder(args);

// Data access (DB + Repositories)
builder.Services.AddInfrastructure(builder.Configuration);

// Settings
builder.Services.Configure<RentalSettings>(builder.Configuration.GetSection("Rental"));

// AutoMapper (עדיין בשימוש ב-Customers וב-Payments)
builder.Services.AddAutoMapper(typeof(MappingProfile));

// Services
builder.Services.AddScoped<IService<CustomerDTO>, CustomerService>();
builder.Services.AddScoped<IService<VehicleResponseDTO, VehicleRequestDTO>, VehiclesService>();
builder.Services.AddScoped<IRentalService, RentalService>();
builder.Services.AddScoped<IService<PaymentDTO>, PaymentService>();

// API
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddHttpLogging(_ => { });
builder.Services.AddOpenApi();
builder.Services.AddControllers();

var app = builder.Build();

app.UseExceptionHandler();
app.UseHttpLogging();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseAuthorization();
app.MapControllers();

app.Run();