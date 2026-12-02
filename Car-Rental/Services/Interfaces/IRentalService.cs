using Services.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Interfaces
{
    public interface IRentalService
    {
        Task<List<RentalResponseDTO>> GetAllAsync();
        Task<RentalResponseDTO?> GetByIdAsync(int id);
        Task<RentalResponseDTO> OpenAsync(CreateRentalRequestDTO request);
        Task<RentalResponseDTO?> CloseAsync(int id);
    }
}
