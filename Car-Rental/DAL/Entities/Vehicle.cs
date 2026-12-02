using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Entities
{
    public class Vehicle
    {
        public int Id { get; set; }
        public required string Manufacturer { get; set; }
        public required string Model { get; set; }
        public required int Year { get; set; }
        public required string LicensePlate { get; set; }
        public required int DailyPrice { get; set; }

        public List<Rental> Rentals { get; set; } = [];
    }
}
