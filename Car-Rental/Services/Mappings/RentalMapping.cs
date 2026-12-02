using System;
using System.Collections.Generic;
using System.Text;

using DAL.Entities;
using Services.DTOs;

namespace Services.Mappings;

public static class RentalMappings
{
    public static RentalResponseDTO ToResponse(this Rental r) => new(
        r.Id,
        r.CustomerId,
        r.Customer?.FullName ?? "",
        r.CarId,
        r.Car is null ? "" : $"{r.Car.Manufacturer} {r.Car.Model}",
        r.StartDate,
        r.EndDate);
}