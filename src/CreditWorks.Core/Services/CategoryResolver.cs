using CreditWorks.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CreditWorks.Core.Services
{
    // Resolves the appropriate vehicle category based on the vehicle's weight.
    public class CategoryResolver
    {
        public VehicleCategory Resolve( decimal weightKg, IEnumerable<VehicleCategory> categories)
        {
            //Check if the weight is less than or equal to zero and throw an exception if it is.
            if (weightKg <= 0)
            {
                throw new ArgumentOutOfRangeException( nameof(weightKg), "Vehicle weight must be greater than zero.");
            }
            //Check if the categories collection is null and throw an exception if it is.
            ArgumentNullException.ThrowIfNull(categories);

            // Find the category where the weight is greater than or equal to the minimum weight and less than the maximum weight (if it exists).
            // and order the results by minimum weight and return the single category that matches, or null if none match.
            var category = categories
                .Where(c =>
                    weightKg >= c.MinWeightKg &&
                    (!c.MaxWeightKg.HasValue ||
                     weightKg < c.MaxWeightKg.Value))
                .OrderBy(c => c.MinWeightKg)
                .SingleOrDefault();

            if (category is null)
            {
                throw new InvalidOperationException(
                    $"No vehicle category exists for weight {weightKg:0.00} kg.");
            }

            return category;
        }
    }
}
