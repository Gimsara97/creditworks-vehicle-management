using CreditWorks.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CreditWorks.Core.Services
{
    // Validates the configuration of vehicle categories to ensure they meet specific criteria.
    public class CategoryConfigurationValidator
    {
        public CategoryValidationResult Validate( IEnumerable<VehicleCategory> categories)
        {
            ArgumentNullException.ThrowIfNull(categories);

            // Order the categories by their minimum weight to facilitate validation.
            var orderedCategories = categories
                .OrderBy(c => c.MinWeightKg)
                .ToList();
            // Check if there are any categories provided.
            if (orderedCategories.Count == 0)
            {
                return CategoryValidationResult.Invalid( "At least one vehicle category is required.");
            }

            // Ensure the first category starts at 0 kg.
            if (orderedCategories[0].MinWeightKg != 0m)
            {
                return CategoryValidationResult.Invalid("The first category must start at 0 kg.");
            }

            // Validate each category for proper weight ranges and ensure there are no gaps or overlaps.
            for (var i = 0; i < orderedCategories.Count; i++)
            {
                var current = orderedCategories[i];
                // Check for negative minimum weight.
                if (current.MinWeightKg < 0)
                {
                    return CategoryValidationResult.Invalid($"Category '{current.Name}' cannot have a negative minimum weight.");
                }
                // Check that the maximum weight is greater than the minimum weight if it is specified.
                if (current.MaxWeightKg.HasValue && current.MaxWeightKg.Value <= current.MinWeightKg)
                {
                    return CategoryValidationResult.Invalid($"Category '{current.Name}' must have a maximum weight greater than its minimum weight.");
                }

                var isLast = i == orderedCategories.Count - 1;
                // If this is not the last category, ensure it is not open-ended and
                // that it does not overlap or leave gaps with the next category.
                if (!isLast)
                {
                    if (!current.MaxWeightKg.HasValue)
                    {
                        return CategoryValidationResult.Invalid($"Category '{current.Name}' cannot be open-ended because another category follows it.");
                    }

                    var next = orderedCategories[i + 1];
                    // Check for gaps between the current category's max weight and the next category's min weight.
                    if (current.MaxWeightKg.Value < next.MinWeightKg)
                    {
                        return CategoryValidationResult.Invalid( $"There is a gap between '{current.Name}' and '{next.Name}'.");
                    }
                    //
                    if (current.MaxWeightKg.Value > next.MinWeightKg)
                    {
                        return CategoryValidationResult.Invalid($"Categories '{current.Name}' and '{next.Name}' overlap.");
                    }
                }
            }
            // Ensure the last category does not have an upper weight limit.
            var lastCategory = orderedCategories[^1];

            if (lastCategory.MaxWeightKg.HasValue)
            {
                return CategoryValidationResult.Invalid($"The final category '{lastCategory.Name}' must not have an upper weight limit.");
            }

            return CategoryValidationResult.Valid();
        }
    }

    // Represents the result of validating vehicle category configurations.
    public sealed record CategoryValidationResult( bool IsValid, string? ErrorMessage)
    {
        public static CategoryValidationResult Valid() => new(true, null);

        public static CategoryValidationResult Invalid(string message) => new(false, message);
    }
}
