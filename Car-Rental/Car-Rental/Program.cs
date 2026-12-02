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
using Services.Settings;
using Infrastructure.Extensions;
var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");


builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHttpLogging(_ => { });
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