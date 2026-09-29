using System;
using System.Collections.Generic;
using System.Text;

namespace CreditWorks.Core.Validation
{
    public class CategoryValidator
    {
        public IReadOnlyList<string> Validate(
            string name,
            decimal minWeightKg,
            decimal? maxWeightKg,
            string iconKey)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(name))
            {
                errors.Add("Category name is required.");
            }
            else if (name.Trim().Length > 100)
            {
                errors.Add("Category name cannot exceed 100 characters.");
            }

            if (string.IsNullOrWhiteSpace(iconKey))
            {
                errors.Add("Category icon is required.");
            }
            else if (iconKey.Trim().Length > 50)
            {
                errors.Add("Category icon cannot exceed 50 characters.");
            }

            if (minWeightKg < 0)
            {
                errors.Add("Minimum weight cannot be negative.");
            }

            if (HasMoreThanTwoDecimalPlaces(minWeightKg))
            {
                errors.Add(
                    "Minimum weight must contain no more than two decimal places.");
            }

            if (maxWeightKg.HasValue)
            {
                if (maxWeightKg.Value <= minWeightKg)
                {
                    errors.Add(
                        "Maximum weight must be greater than minimum weight.");
                }

                if (HasMoreThanTwoDecimalPlaces(maxWeightKg.Value))
                {
                    errors.Add(
                        "Maximum weight must contain no more than two decimal places.");
                }
            }

            return errors;
        }

        private static bool HasMoreThanTwoDecimalPlaces(decimal value)
        {
            return decimal.Round(
                value,
                2,
                MidpointRounding.ToZero) != value;
        }
    }
}
