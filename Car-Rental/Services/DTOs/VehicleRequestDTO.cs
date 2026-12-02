using System;
using System.Collections.Generic;
using System.Text;



using System.ComponentModel.DataAnnotations;

namespace Services.DTOs;

public record VehicleRequestDTO(
    [Required, StringLength(50)] string Manufacturer,
    [Required, StringLength(50)] string Model,
    [Range(1990, 2030)] int Year,
    [Required, RegularExpression(@"^\d{2,3}-\d{2,3}-\d{2,3}$")] string LicensePlate,
    [Range(1, 10000)] int DailyPrice);