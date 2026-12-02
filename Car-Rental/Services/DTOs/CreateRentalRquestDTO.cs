using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
namespace Services.DTOs;

public record CreateRentalRequestDTO(
    [Range(1, int.MaxValue)] int CustomerId,
    [Range(1, int.MaxValue)] int CarId);