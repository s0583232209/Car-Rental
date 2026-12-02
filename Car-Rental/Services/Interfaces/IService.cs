using Services.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Services.Interfaces
{
    public interface IService<T>
    {
        Task<List<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task<bool> DeleteAsync(int id);
        Task<bool> UpdateAsync(T entity);
        Task<bool> AddAsync(T entity);
    }
    public interface IService<TResponse, TRequest>
    {
        Task<List<TResponse>> GetAllAsync();
        Task<TResponse?> GetByIdAsync(int id);
        Task<TResponse> AddAsync(TRequest request);
        Task<bool> UpdateAsync(int id, TRequest request);
        Task<bool> DeleteAsync(int id);
    }
}
