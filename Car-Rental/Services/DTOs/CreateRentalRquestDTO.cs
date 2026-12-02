using System;
using System.Collections.Generic;
using System.Text;
namespace Services.DTOs;

public record CreateRentalRequestDTO(int CustomerId, int CarId);
