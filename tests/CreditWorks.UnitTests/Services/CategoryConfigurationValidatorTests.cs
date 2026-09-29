using CreditWorks.Core.Entities;
using CreditWorks.Core.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace CreditWorks.UnitTests.Services
{
    // Test class for the CategoryConfigurationValidator service.
    public class CategoryConfigurationValidatorTests
    {
        private readonly CategoryConfigurationValidator _validator = new();

        // Test cases for validating with contiguous ranges, gaps between ranges, overlapping ranges for given vehicle categories.
        [Fact]
        public void Validate_WithContiguousRanges_ReturnsValid()
        {
            // Arrange
            var categories = CreateValidCategories();

            // Act
            var result = _validator.Validate(categories);

            // Assert
            Assert.True(result.IsValid);
            Assert.Null(result.ErrorMessage);
        }

        // Test case for validating with a gap between ranges for given vehicle categories.
        [Fact]
        public void Validate_WithGapBetweenRanges_ReturnsInvalid()
        {
            // Arrange
            var categories = new[]
            {
            CreateCategory("Light", 0m, 500m),
            CreateCategory("Medium", 600m, 2500m),
            CreateCategory("Heavy", 2500m, null)
        };

            // Act
            var result = _validator.Validate(categories);

            // Assert
            Assert.False(result.IsValid);
            Assert.Contains("gap", result.ErrorMessage!,
                StringComparison.OrdinalIgnoreCase);
        }
        // Test case for validating with overlapping ranges for given vehicle categories.
        [Fact]
        public void Validate_WithOverlappingRanges_ReturnsInvalid()
        {
            // Arrange
            var categories = new[]
            {
            CreateCategory("Light", 0m, 600m),
            CreateCategory("Medium", 500m, 2500m),
            CreateCategory("Heavy", 2500m, null)
        };

            // Act
            var result = _validator.Validate(categories);

            // Assert
            Assert.False(result.IsValid);
            Assert.Contains("overlap", result.ErrorMessage!,
                StringComparison.OrdinalIgnoreCase);
        }
        // Test case for validating when the first category does not start at zero for given vehicle categories.
        [Fact]
        public void Validate_WhenFirstCategoryDoesNotStartAtZero_ReturnsInvalid()
        {
            var categories = new[]
            {
            CreateCategory("Light", 100m, 500m),
            CreateCategory("Medium", 500m, 2500m),
            CreateCategory("Heavy", 2500m, null)
        };

            var result = _validator.Validate(categories);

            Assert.False(result.IsValid);
            Assert.Contains("start at 0", result.ErrorMessage!,
                StringComparison.OrdinalIgnoreCase);
        }
        // Test case for validating when the final category has an invalid upper limit for given vehicle categories.
        [Fact]
        public void Validate_WhenFinalCategoryHasUpperLimit_ReturnsInvalid()
        {
            var categories = new[]
            {
            CreateCategory("Light", 0m, 500m),
            CreateCategory("Medium", 500m, 2500m),
            CreateCategory("Heavy", 2500m, 10000m)
        };

            var result = _validator.Validate(categories);

            Assert.False(result.IsValid);
            Assert.Contains("upper weight limit", result.ErrorMessage!,
                StringComparison.OrdinalIgnoreCase);
        }
        // Test case for validating when a non-final category is open-ended and invalid upper limit for given vehicle categories.
        [Fact]
        public void Validate_WhenNonFinalCategoryIsOpenEnded_ReturnsInvalid()
        {
            var categories = new[]
            {
            CreateCategory("Light", 0m, null),
            CreateCategory("Medium", 500m, 2500m),
            CreateCategory("Heavy", 2500m, null)
        };

            var result = _validator.Validate(categories);

            Assert.False(result.IsValid);
        }
        // Test case for validating when no categories are provided
        [Fact]
        public void Validate_WithNoCategories_ReturnsInvalid()
        {
            var result = _validator.Validate(
                Array.Empty<VehicleCategory>());

            Assert.False(result.IsValid);
        }

        // valid vehicle categories for testing purposes
        private static VehicleCategory[] CreateValidCategories()
        {
            return
            [
                CreateCategory("Light", 0m, 500m),
                CreateCategory("Medium", 500m, 2500m),
                CreateCategory("Heavy", 2500m, null)
            ];
        }
        // Helper method to create a VehicleCategory instance with the specified parameters
        private static VehicleCategory CreateCategory( string name, decimal minWeight, decimal? maxWeight)
        {
            return new VehicleCategory
            {
                Name = name,
                MinWeightKg = minWeight,
                MaxWeightKg = maxWeight,
                IconKey = "test-icon"
            };
        }
    }
}
