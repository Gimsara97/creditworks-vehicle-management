using CreditWorks.Core.Entities;
using CreditWorks.Core.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace CreditWorks.UnitTests.Services
{
    // Test class for the CategoryResolver service.
    public class CategoryResolverTests
    {
        private readonly CategoryResolver _resolver = new();

        private readonly VehicleCategory[] _categories =
        [
            new()
        {
            Id = 1,
            Name = "Light",
            MinWeightKg = 0m,
            MaxWeightKg = 500m,
            IconKey = "car"
        },
        new()
        {
            Id = 2,
            Name = "Medium",
            MinWeightKg = 500m,
            MaxWeightKg = 2500m,
            IconKey = "van"
        },
        new()
        {
            Id = 3,
            Name = "Heavy",
            MinWeightKg = 2500m,
            MaxWeightKg = null,
            IconKey = "truck"
        }
        ];
        // Test cases for resolving vehicle categories based on weight and validating the expected category returned.
        [Theory]
        [InlineData(0.01, "Light")]
        [InlineData(499.99, "Light")]
        [InlineData(500.00, "Medium")]
        [InlineData(500.01, "Medium")]
        [InlineData(2499.99, "Medium")]
        [InlineData(2500.00, "Heavy")]
        [InlineData(10000.00, "Heavy")]
        public void Resolve_WithValidWeight_ReturnsExpectedCategory( decimal weightKg, string expectedCategory)
        {
            var result = _resolver.Resolve(weightKg, _categories);

            Assert.Equal(expectedCategory, result.Name);
        }
        // Test cases for resolving vehicle categories with non-positive weights and validating that an ArgumentOutOfRangeException is thrown.
        [Theory]
        [InlineData(0)]
        [InlineData(-0.01)]
        [InlineData(-100)]
        public void Resolve_WithNonPositiveWeight_ThrowsArgumentOutOfRangeException(decimal weightKg)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => _resolver.Resolve(weightKg, _categories));
        }
        // Test case for resolving vehicle categories when no category matches the given weight and validating that an InvalidOperationException is thrown.
        [Fact]
        public void Resolve_WhenNoCategoryMatches_ThrowsInvalidOperationException()
        {
            var categories = new[]
            {
            new VehicleCategory
            {
                Name = "Light",
                MinWeightKg = 0m,
                MaxWeightKg = 500m,
                IconKey = "car"
            },

            new VehicleCategory
            {
                Name = "Heavy",
                MinWeightKg = 1000m,
                MaxWeightKg = null,
                IconKey = "truck"
            }
        };

            Assert.Throws<InvalidOperationException>(
                () => _resolver.Resolve(750m, categories));
        }
        // Test case for resolving vehicle categories after the category ranges have changed and validating that the updated category is returned.
        [Fact]
        public void Resolve_AfterCategoryRangesChange_ReturnsUpdatedCategory()
        {
            // Original configuration
            var originalCategories = new[]
            {
                new VehicleCategory
                {
                    Name = "Light",
                    MinWeightKg = 0m,
                    MaxWeightKg = 500m,
                    IconKey = "car"
                },
                new VehicleCategory
                {
                    Name = "Medium",
                    MinWeightKg = 500m,
                    MaxWeightKg = 2500m,
                    IconKey = "van"
                },
                new VehicleCategory
                {
                    Name = "Heavy",
                    MinWeightKg = 2500m,
                    MaxWeightKg = null,
                    IconKey = "truck"
                }
            };

            var originalResult = _resolver.Resolve(2200m, originalCategories);

            Assert.Equal("Medium", originalResult.Name);

            // Category configuration changes.
            var updatedCategories = new[]
            {
                new VehicleCategory
                {
                    Name = "Light",
                    MinWeightKg = 0m,
                    MaxWeightKg = 500m,
                    IconKey = "car"
                },
                new VehicleCategory
                {
                    Name = "Medium",
                    MinWeightKg = 500m,
                    MaxWeightKg = 2000m,
                    IconKey = "van"
                },
                new VehicleCategory
                {
                    Name = "Heavy",
                    MinWeightKg = 2000m,
                    MaxWeightKg = null,
                    IconKey = "truck"
                }
            };

            var updatedResult =_resolver.Resolve(2200m, updatedCategories);

            Assert.Equal("Heavy", updatedResult.Name);
        }
    }
}
