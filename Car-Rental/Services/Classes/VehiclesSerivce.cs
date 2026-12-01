using AutoMapper;
using DAL.Entities;
using DAL.Interfaces;
using Services.DTOs;
using Services.Interfaces;

namespace Services.Classes;

public class VehiclesService : IService<VehicleDTO>
{
    private readonly IRepository<Vehicle> _repo;
    private readonly IMapper _mapper;

    public VehiclesService(
        IRepository<Vehicle> repo,
        IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<List<VehicleDTO>> GetAllAsync()
    {
        var vehicles = await _repo.GetAllAsync();

        return  _mapper.Map<List<VehicleDTO>>(vehicles);
    }

    public async Task<VehicleDTO?> GetByIdAsync(int id)
    {
        var vehicle = await _repo.GetByIdAsync(id);

        if (vehicle == null)
            return null;

        return _mapper.Map<VehicleDTO>(vehicle);
    }

    public async Task<bool> AddAsync(VehicleDTO dto)
    {
        var vehicle =  _mapper.Map<Vehicle>(dto);

        return await _repo.AddAsync(vehicle);

    }

    public async Task<bool> UpdateAsync(VehicleDTO dto)
    {
        var vehicle = _mapper.Map<Vehicle>(dto);

        return await _repo.UpdateAsync(vehicle);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _repo.DeleteAsync(id);
    }
}