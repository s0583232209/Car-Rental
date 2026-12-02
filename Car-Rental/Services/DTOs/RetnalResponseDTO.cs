using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DTOs;

public record RentalResponseDTO(
    int Id,
    int CustomerId,
    string CustomerName,
    int CarId,
    string CarDescription,
    DateTime StartDate,
    DateTime? EndDate);
