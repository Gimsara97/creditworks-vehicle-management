using CreditWorks.Core.DTOs.Vehicles;
using CreditWorks.Core.Validation;
using System;
using System.Collections.Generic;
using System.Text;

namespace CreditWorks.UnitTests.Validation
{
    // Test class for the VehicleValidator service.
    public class VehicleValidatorTests
    {
        private readonly VehicleValidator _validator = new();
        // Create a valid CreateVehicleRequest object for testing purposes.
        [Fact]
        public void Validate_WithValidVehicle_ReturnsNoErrors()
        {
            var request = CreateValidRequest();

            var errors = _validator.Validate(request, 2026);

            Assert.Empty(errors);
        }
        // Test case for validating an empty owner name.
        [Fact]
        public void Validate_WithEmptyOwnerName_ReturnsError()
        {
            var request = CreateValidRequest();
            request.OwnerName = " ";

            var errors = _validator.Validate(request, 2026);

            Assert.Contains(
                errors,
                e => e.Contains(
                    "Owner name",
                    StringComparison.OrdinalIgnoreCase));
        }
        // Test case for validating an invalid manufacturer ID.
        [Fact]
        public void Validate_WithInvalidManufacturer_ReturnsError()
        {
            var request = CreateValidRequest();
            request.ManufacturerId = 0;

            var errors = _validator.Validate(request, 2026);

            Assert.Contains(
                errors,
                e => e.Contains(
                    "Manufacturer",
                    StringComparison.OrdinalIgnoreCase));
        }
        // Test case for validating an unreasonable year of manufacture.
        [Theory]
        [InlineData(1800)]
        [InlineData(2028)]
        public void Validate_WithUnreasonableYear_ReturnsError(int year)
        {
            var request = CreateValidRequest();
            request.YearOfManufacture = year;

            var errors = _validator.Validate(request, 2026);

            Assert.Contains(
                errors,
                e => e.Contains(
                    "Year",
                    StringComparison.OrdinalIgnoreCase));
        }
        // Test case for validating a zero weight.
        [Fact]
        public void Validate_WithZeroWeight_ReturnsError()
        {
            var request = CreateValidRequest();
            request.WeightKg = 0m;

            var errors = _validator.Validate(request, 2026);

            Assert.Contains(
                errors,
                e => e.Contains(
                    "Weight",
                    StringComparison.OrdinalIgnoreCase));
        }
        // Test case for validating a negative weight.
        [Fact]
        public void Validate_WithNegativeWeight_ReturnsError()
        {
            var request = CreateValidRequest();
            request.WeightKg = -10m;

            var errors = _validator.Validate(request, 2026);

            Assert.Contains(
                errors,
                e => e.Contains(
                    "Weight",
                    StringComparison.OrdinalIgnoreCase));
        }
        // Test case for validating a weight with more than two decimal places.
        [Fact]
        public void Validate_WithMoreThanTwoDecimalPlaces_ReturnsError()
        {
            var request = CreateValidRequest();
            request.WeightKg = 1850.755m;

            var errors = _validator.Validate(request, 2026);

            Assert.Contains(
                errors,
                e => e.Contains(
                    "decimal",
                    StringComparison.OrdinalIgnoreCase));
        }
        // Helper method to create a valid CreateVehicleRequest object.
        private static CreateVehicleRequest CreateValidRequest()
        {
            return new CreateVehicleRequest
            {
                OwnerName = "John Smith",
                ManufacturerId = 1,
                YearOfManufacture = 2020,
                WeightKg = 1850.75m
            };
        }
    }
}
