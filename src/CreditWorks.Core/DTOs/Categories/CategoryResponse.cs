namespace CreditWorks.Core.DTOs.Categories
{
    public class CategoryResponse
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal MinWeightKg { get; set; }

        public decimal? MaxWeightKg { get; set; }

        public string IconKey { get; set; } = string.Empty;
    }
}
