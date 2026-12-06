using System;
using System.Collections.Generic;
using System.Text;

namespace CreditWorks.Core.DTOs.Vehicles
{
    public class UpdateVehicleRequest
    {
        public string OwnerName { get; set; } = string.Empty;

        public int ManufacturerId { get; set; }

        public int YearOfManufacture { get; set; }

        public decimal WeightKg { get; set; }
    }
}
