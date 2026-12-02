using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DTOs;

public record VehicleRequestDTO(
    string Manufacturer,
    string Model,
    int Year,
    string LicensePlate,
    int DailyPrice);