using CreditWorks.Core.DTOs.Categories;
using CreditWorks.Core.DTOs.Manufacturers;

namespace CreditWorks.Core.DTOs.Vehicles
{
    public class VehicleResponse
    {
        public int Id { get; set; }

        public string OwnerName { get; set; } = string.Empty;

        public ManufacturerResponse Manufacturer { get; set; } = null!;

        public int YearOfManufacture { get; set; }

        public decimal WeightKg { get; set; }

        public CategoryResponse Category { get; set; } = null!;
    }
}
