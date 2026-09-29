using CreditWorks.Core.DTOs.Vehicles;
using System;
using System.Collections.Generic;
using System.Text;

namespace CreditWorks.Core.Validation
{
    public class VehicleValidator
    {
        public IReadOnlyList<string> Validate(
            CreateVehicleRequest request,
            int currentYear)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(request.OwnerName))
            {
                errors.Add("Owner name is required.");
            }
            else if (request.OwnerName.Trim().Length > 150)
            {
                errors.Add("Owner name cannot exceed 150 characters.");
            }

            if (request.ManufacturerId <= 0)
            {
                errors.Add("Manufacturer is required.");
            }

            if (request.YearOfManufacture < 1886 ||
                request.YearOfManufacture > currentYear + 1)
            {
                errors.Add(
                    $"Year of manufacture must be between 1886 and {currentYear + 1}.");
            }

            if (request.WeightKg <= 0)
            {
                errors.Add("Weight must be greater than zero.");
            }

            if (decimal.Round(
                    request.WeightKg,
                    2,
                    MidpointRounding.ToZero) != request.WeightKg)
            {
                errors.Add(
                    "Weight must contain no more than two decimal places.");
            }

            return errors;
        }
    }
}
