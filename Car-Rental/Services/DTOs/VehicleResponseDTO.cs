using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DTOs;

public record VehicleResponseDTO(
    int Id,
    string Manufacturer,
    string Model,
    int Year,
    string LicensePlate,
    int DailyPrice);
