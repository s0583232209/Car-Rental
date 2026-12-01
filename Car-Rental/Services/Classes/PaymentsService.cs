using AutoMapper;
using DAL.Entities;
using DAL.Interfaces;
using Services.DTOs;
using Services.Interfaces;

namespace Services.Classes;

public class PaymentService : IService<PaymentDTO>
{
    private readonly IRepository<Payment> _repo;
    private readonly IMapper _mapper;

    public PaymentService(
        IRepository<Payment> repo,
        IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<List<PaymentDTO>> GetAllAsync()
    {
        var payments = await _repo.GetAllAsync();
        return _mapper.Map<List<PaymentDTO>>(payments);
    }

    public async Task<PaymentDTO?> GetByIdAsync(int id)
    {
        var payment = await _repo.GetByIdAsync(id);

        return payment == null
            ? null
            :  _mapper.Map<PaymentDTO>(payment);
    }

    public async Task<bool> AddAsync(PaymentDTO dto)
    {
        var payment = _mapper.Map<Payment>(dto);

        payment.PaymentDate = DateTime.UtcNow;

        return  await _repo.AddAsync(payment);

    }

    public async Task<bool> UpdateAsync(PaymentDTO dto)
    {
        var payment = _mapper.Map<Payment>(dto);
        return await _repo.UpdateAsync(payment);
    }

    public async Task<bool> DeleteAsync (int id)
    {
        return await _repo.DeleteAsync(id);
    }
}