using DAL.Entities;
using DAL.Interfaces;
using Services.DTOs;
using Services.Interfaces;
using Services.Mappings;

namespace Services.Classes;

public class VehiclesService : IService<VehicleResponseDTO, VehicleRequestDTO>
{
    private readonly IRepository<Vehicle> _repo;

    public VehiclesService(IRepository<Vehicle> repo) => _repo = repo;

    public async Task<List<VehicleResponseDTO>> GetAllAsync()
    {
        var vehicles = await _repo.GetAllAsync();
        return vehicles.Select(v => v.ToResponse()).ToList();
    }

    public async Task<VehicleResponseDTO?> GetByIdAsync(int id)
    {
        var vehicle = await _repo.GetByIdAsync(id);
        return vehicle?.ToResponse();
    }

    public async Task<VehicleResponseDTO> AddAsync(VehicleRequestDTO request)
    {
        var vehicle = request.ToEntity();
        await _repo.AddAsync(vehicle);
        return vehicle.ToResponse();
    }

    public async Task<bool> UpdateAsync(int id, VehicleRequestDTO request)
    {
        var vehicle = await _repo.GetByIdAsync(id);
        if (vehicle is null) return false;

        vehicle.Manufacturer = request.Manufacturer;
        vehicle.Model = request.Model;
        vehicle.Year = request.Year;
        vehicle.LicensePlate = request.LicensePlate;
        vehicle.DailyPrice = request.DailyPrice;

        return await _repo.UpdateAsync(vehicle);
    }

    public async Task<bool> DeleteAsync(int id) => await _repo.DeleteAsync(id);
}