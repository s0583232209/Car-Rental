
using AutoMapper;
using DAL.Entities;
using DAL.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Services.DTOs;
using Services.Exceptions;
using Services.Interfaces;
using Services.Mappings;
using Services.Settings;
using Microsoft.Extensions.Logging;
namespace Services.Classes;

public class RentalService : IRentalService
{

    private readonly IRepository<Rental> _repo;
    private readonly IRepository<Vehicle> _vehicles;
    private readonly IRepository<Customer> _customers;
    private readonly RentalSettings _settings;                 // ← חדש
    private readonly ILogger<RentalService> _logger;

    public RentalService(
        IRepository<Rental> repo,
        IRepository<Vehicle> vehicles,
        IRepository<Customer> customers,
        IOptions<RentalSettings> options,                      // ← חדש
        ILogger<RentalService> logger
      )
    {
        _repo = repo;
        _vehicles = vehicles;
        _customers = customers;
        _settings = options.Value;
        _logger = logger;
    }

    public async Task<List<RentalResponseDTO>> GetAllAsync()
    {
        var rentals = await _repo.GetAllAsync();

        return rentals.Select(r => r.ToResponse()).ToList();
    }

    public async Task<RentalResponseDTO?> GetByIdAsync(int id)
    {
        var rental = await _repo.GetByIdAsync(id);

        if (rental == null)
            return null;

        return rental?.ToResponse();
    }


    public async Task<RentalResponseDTO> OpenAsync(CreateRentalRequestDTO dto)
    {
        
        var customer = await _customers.GetByIdAsync(dto.CustomerId)
            ?? throw new NotFoundException($"Customer {dto.CustomerId} not found");

        var car = await _vehicles.GetByIdAsync(dto.CarId)
            ?? throw new NotFoundException($"Vehicle {dto.CarId} not found");

        if (car.Rentals.Any(r => r.EndDate == null))
            throw new ConflictException($"Vehicle {dto.CarId} is already rented");

        var rental = new Rental
        {
            CustomerId = dto.CustomerId,
            CarId = dto.CarId,
            StartDate = DateTime.UtcNow
        };

        await _repo.AddAsync(rental);

        var created = await _repo.GetByIdAsync(rental.Id);
        _logger.LogInformation("Rental {RentalId} opened for car {CarId}", rental.Id, dto.CarId);
        return created!.ToResponse();
    }
    public async Task<RentalResponseDTO?> CloseAsync(int rentalId)
    {
        var rental = await _repo.GetByIdAsync(rentalId);//load the rental from the database
        if (rental is null) return null;
        if (rental.EndDate < DateTime.UtcNow) throw new ConflictException("Rental already closed");//error handling if the rental is already closed
        rental.EndDate = DateTime.UtcNow;//finish the rental by setting the end date to now
        var vehicle = await _vehicles.GetByIdAsync(rental.CarId);//get the vehicle associated with the rental
        if (vehicle == null)//error handling if the vehicle is not found
            throw new NotFoundException("Vehicle not found");
        var days = (int)Math.Ceiling((rental.EndDate.Value - rental.StartDate).TotalDays);//clauculate the number of days the rental lasted
        var totalPrice = days * vehicle.DailyPrice;//claculate the total price of the rental
        // Update the rental
        await _repo.UpdateAsync(rental);
        // Optionally, you can return the updated rental with the total price
        return rental.ToResponse();
    }

}