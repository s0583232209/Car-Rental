using AutoMapper;
using DAL.Entities;
using DAL.Interfaces;
using Services.DTOs;
using Services.Interfaces;

namespace Services.Classes;

public class CustomerService : IService<CustomerDTO>
{
    private readonly IRepository<Customer> _repo;
    private readonly IMapper _mapper;

    public CustomerService(
        IRepository<Customer> repo,
        IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<List<CustomerDTO>> GetAllAsync()
    {
        var customers = await _repo.GetAllAsync();  
        return  _mapper.Map<List<CustomerDTO>>(customers);
    }

    public async Task<CustomerDTO?> GetByIdAsync(int id)
    {
        var customer = await _repo.GetByIdAsync(id);

        if (customer == null)
            return null;

        return  _mapper.Map<CustomerDTO>(customer);
    }

    public async Task<bool> AddAsync(CustomerDTO dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FullName))
            return false;

        var customer = _mapper.Map<Customer>(dto);

        return await _repo.AddAsync(customer);
    }

    public async Task<bool>UpdateAsync(CustomerDTO dto)
    {
        var customer =  _mapper.Map<Customer>(dto);

        return await _repo.UpdateAsync(customer);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _repo.DeleteAsync (id);
    }
}