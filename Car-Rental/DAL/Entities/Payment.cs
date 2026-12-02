using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Entities
{
    public class Payment
    {
        public int Id { get; set; }

        public required int RentalId { get; set; }
        public required Rental Rental { get; set; }

        public required decimal TotalPrice { get; set; }
        public required DateTime PaymentDate { get; set; }
    }
}
