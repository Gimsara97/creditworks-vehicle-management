using System;
using System.Collections.Generic;
using System.Text;

namespace CreditWorks.Middleware.Models
{
    public sealed class VehicleDto
    {
        public int Id { get; set; }

        public string OwnerName { get; set; } = "";

        public ManufacturerDto Manufacturer { get; set; } = new();

        public int YearOfManufacture { get; set; }

        public decimal WeightKg { get; set; }

        public CategoryDto Category { get; set; } = new();
    }

    public sealed class ManufacturerDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";
    }

    public sealed class CategoryDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";
    }
}
