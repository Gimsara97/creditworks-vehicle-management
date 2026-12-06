using CreditWorks.Core.Validation;
using System;
using System.Collections.Generic;
using System.Text;

namespace CreditWorks.UnitTests.Validation { 

    // Test class for the CategoryValidator service.
    public class CategoryValidatorTests
    {
        private readonly CategoryValidator _validator = new();

        // Test cases for validating category properties such as name, icon, minimum weight, maximum weight, and decimal places.
        [Fact]
        public void Validate_WithValidCategory_ReturnsNoErrors()
        {
            var errors = _validator.Validate(
                "Medium",
                500m,
                2500m,
                "airport_shuttle");

            Assert.Empty(errors);
        }
        
        // Test case for validating an empty category name.
        [Fact]
        public void Validate_WithEmptyName_ReturnsError()
        {
            var errors = _validator.Validate(
                "",
                500m,
                2500m,
                "airport_shuttle");

            Assert.Contains(
                errors,
                error => error.Contains(
                    "name",
                    StringComparison.OrdinalIgnoreCase));
        }

        // Test case for validating an empty icon key.
        [Fact]
        public void Validate_WithEmptyIcon_ReturnsError()
        {
            var errors = _validator.Validate(
                "Medium",
                500m,
                2500m,
                "");

            Assert.Contains(
                errors,
                error => error.Contains(
                    "icon",
                    StringComparison.OrdinalIgnoreCase));
        }

        // Test case for validating a negative minimum weight.
        [Fact]
        public void Validate_WithNegativeMinimumWeight_ReturnsError()
        {
            var errors = _validator.Validate(
                "Medium",
                -1m,
                2500m,
                "airport_shuttle");

            Assert.Contains(
                errors,
                error => error.Contains(
                    "negative",
                    StringComparison.OrdinalIgnoreCase));
        }
    
        // Test case for validating when maximum weight is equal to minimum weight.
        [Fact]
        public void Validate_WhenMaximumIsEqualToMinimum_ReturnsError()
        {
            var errors = _validator.Validate(
                "Medium",
                500m,
                500m,
                "airport_shuttle");

            Assert.Contains(
                errors,
                error => error.Contains(
                    "greater",
                    StringComparison.OrdinalIgnoreCase));
        }
        
        // Test case for validating when maximum weight is less than minimum weight.
        [Fact]
        public void Validate_WithMoreThanTwoDecimalPlaces_ReturnsError()
        {
            var errors = _validator.Validate(
                "Medium",
                500.123m,
                2500m,
                "airport_shuttle");

            Assert.Contains(
                errors,
                error => error.Contains(
                    "decimal",
                    StringComparison.OrdinalIgnoreCase));
        }
    }
}
