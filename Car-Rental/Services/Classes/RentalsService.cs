
using AutoMapper;
using DAL.Entities;
using DAL.Interfaces;
using Services.DTOs;
using Services.Interfaces;

namespace Services.Classes;

public class RentalService : IService<RentalDTO>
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

    public async Task<List<RentalDTO>> GetAllAsync()
    {
        var rentals = await _repo.GetAllAsync();

        return  _mapper.Map<List<RentalDTO>>(rentals);
    }

    public async Task<RentalDTO?> GetByIdAsync(int id)
    {
        var rental = await _repo.GetByIdAsync(id);

        if (rental == null)
            return null;

        return _mapper.Map<RentalDTO>(rental);
    }

    public async Task<bool> AddAsync(RentalDTO dto)
    {
        var rental = _mapper.Map<Rental>(dto);

        rental.StartDate = DateTime.UtcNow;
        //rental.TotalPrice = 0;

        return await _repo.AddAsync(rental);
    }

    public async Task<bool> UpdateAsync(RentalDTO dto)
    {
        var vehicle = await _vehicles.GetByIdAsync(dto.Car.Id);

        var endDate = DateTime.UtcNow;

        var days = (int)Math.Ceiling(
            (endDate - dto.StartDate).TotalDays);

        dto.EndDate = endDate;

        var rental = _mapper.Map<Rental>(dto);

        //rental.TotalPrice =
        //    days * (vehicle?.DailyPrice ?? 0);

        return await _repo.UpdateAsync(rental);
    }

    public async  Task<bool> DeleteAsync(int id)
    {
        return await _repo.DeleteAsync(id);
    }
}