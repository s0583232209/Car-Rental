using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Options;
namespace Services.Settings
{
    public class RentalSettings
    {
        public int MaxOpenRentalsPerCustomer { get; set; }
    }
}
