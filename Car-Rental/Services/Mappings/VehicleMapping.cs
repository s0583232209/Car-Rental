using System;
using System.Collections.Generic;
using System.Text;
using DAL.Entities;
using Services.DTOs;

namespace Services.Mappings;


public static class VehicleMappings
{
    public static VehicleResponseDTO ToResponse(this Vehicle v) => new(
        v.Id,
        v.Manufacturer,
        v.Model,
        v.Year,
        v.LicensePlate,
        v.DailyPrice);

    public static Vehicle ToEntity(this VehicleRequestDTO r) => new()
    {
        Manufacturer = r.Manufacturer,
        Model = r.Model,
        Year = r.Year,
        LicensePlate = r.LicensePlate,
        DailyPrice = r.DailyPrice
    };
}
