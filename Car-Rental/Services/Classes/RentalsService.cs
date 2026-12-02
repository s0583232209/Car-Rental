
using AutoMapper;
using DAL.Entities;
using DAL.Interfaces;
using Services.DTOs;
using Services.Interfaces;
using Services.Mappings;
using System.Security.Cryptography.X509Certificates;

namespace Services.Classes;

public class RentalService : IRentalService
{

    private readonly IRepository<Rental> _repo;
    private readonly IRepository<Vehicle> _vehicles;
    private readonly IRepository<Customer> _customers;
    private readonly IMapper _mapper;


    public RentalService(
        IRepository<Rental> repo,
        IRepository<Vehicle> vehicles,
        IRepository<Customer> customers,
        IMapper mapper)
    {
        _repo = repo;
        _vehicles = vehicles;
        _customers = customers;
        _mapper = mapper;
    }

    public async Task<List<RentalResponseDTO>> GetAllAsync()
    {
        var rentals = await _repo.GetAllAsync();

        return  _mapper.Map<List<RentalResponseDTO>>(rentals);
    }

    public async Task<RentalResponseDTO?> GetByIdAsync(int id)
    {
        var rental = await _repo.GetByIdAsync(id);

        if (rental == null)
            return null;

        return _mapper.Map<RentalResponseDTO>(rental);
    }

    
    public async Task<RentalResponseDTO> OpenAsync(CreateRentalRequestDTO dto)
    {
        var rental = new Rental
        {
            CustomerId = dto.CustomerId,
            CarId = dto.CarId,
            StartDate = DateTime.UtcNow
        };

        await _repo.AddAsync(rental);

        // טוענים מחדש כדי לקבל את Customer ואת Car (בזכות ה-Include ב-Repository)
        var created = await _repo.GetByIdAsync(rental.Id);
        return created!.ToResponse();
    }
    public async Task<RentalResponseDTO?> CloseAsync(int rentalId)
    {
        var rental = await _repo.GetByIdAsync(rentalId);//load the rental from the database
        if (rental == null)//if the rental is not found, throw an exception
            throw new Exception("Rental not found");
        rental.EndDate = DateTime.UtcNow;//finish the rental by setting the end date to now
        var vehicle = await _vehicles.GetByIdAsync(rental.CarId);//get the vehicle associated with the rental
        if (vehicle == null)//error handling if the vehicle is not found
            throw new Exception("Vehicle not found");
        var days = (int)Math.Ceiling((rental.EndDate.Value - rental.StartDate).TotalDays);//clauculate the number of days the rental lasted
        var totalPrice = days * vehicle.DailyPrice;//claculate the total price of the rental
        // Update the rental
        await _repo.UpdateAsync(rental);
        // Optionally, you can return the updated rental with the total price
        return rental.ToResponse();
    }

}