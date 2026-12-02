using DAL.Data;
using DAL.Entities;
using DAL.Interfaces;
using DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<AppDbContext>(options =>
            options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 0))));

        services.AddScoped<IRepository<Customer>, CustomerRepository>();
        services.AddScoped<IRepository<Vehicle>, VehicleRepository>();
        services.AddScoped<IRepository<Rental>, RentalRepository>();
        services.AddScoped<IRepository<Payment>, PaymentRepository>();

        return services;
    }
}