using System;
using System.Collections.Generic;
using System.Text;

namespace CreditWorks.Core.DTOs.Categories
{
    public class CategoryConfigurationItemRequest
    {
        public int? Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal MinWeightKg { get; set; }

        public decimal? MaxWeightKg { get; set; }

        public string IconKey { get; set; } = string.Empty;
    }
}
