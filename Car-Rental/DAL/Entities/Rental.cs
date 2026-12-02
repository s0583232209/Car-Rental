using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Entities
{
    public class Rental
    {
        public int Id { get; set; }

        public required int CustomerId { get; set; }
        public Customer? Customer { get; set; } = null;

        public required int CarId { get; set; }
        public Vehicle? Car { get; set; } = null;

        public required DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; } = null;

    }
}
