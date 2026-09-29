using CreditWorks.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace CreditWorks.Infrastructure.Data.Configurations
{
    // Represents the configuration for the VehicleCategory entity.
    public class VehicleCategoryConfiguration : IEntityTypeConfiguration<VehicleCategory>
    {
        public void Configure(EntityTypeBuilder<VehicleCategory> builder)
        {
            // Map the VehicleCategory entity to the "VehicleCategories" table in the database.
            builder.ToTable("VehicleCategories");
            // Set the primary key for the VehicleCategory entity.
            builder.HasKey(x => x.Id);
            // Configure the properties of the VehicleCategory entity.
            builder.Property(x => x.Name)
                .HasMaxLength(100)
                .IsRequired();
            // Configure the MinWeightKg property with precision and required constraint.
            builder.Property(x => x.MinWeightKg)
                .HasPrecision(10, 2)
                .IsRequired();
            // Configure the MaxWeightKg property with precision.
            builder.Property(x => x.MaxWeightKg)
                .HasPrecision(10, 2);
            // Configure the IconKey property with maximum length and required constraint.
            builder.Property(x => x.IconKey)
                .HasMaxLength(50)
                .IsRequired();
            // Ensure that the Name property is unique across all VehicleCategory records.
            builder.HasIndex(x => x.Name)
                .IsUnique();
            // Add a check constraint to ensure that MinWeightKg is non-negative.
            builder.ToTable(
                table => table.HasCheckConstraint(
                    "CK_VehicleCategories_MinWeight_NonNegative",
                    "[MinWeightKg] >= 0"));
            // Add a check constraint to ensure that MaxWeightKg is either null or greater than MinWeightKg.
            builder.ToTable(
                table => table.HasCheckConstraint(
                    "CK_VehicleCategories_ValidRange",
                    "[MaxWeightKg] IS NULL OR [MaxWeightKg] > [MinWeightKg]"));
            // Seed initial data for the VehicleCategory entity.
            builder.HasData(
                new VehicleCategory
                {
                    Id = 1,
                    Name = "Light",
                    MinWeightKg = 0m,
                    MaxWeightKg = 500m,
                    IconKey = "directions_car"
                },
                new VehicleCategory
                {
                    Id = 2,
                    Name = "Medium",
                    MinWeightKg = 500m,
                    MaxWeightKg = 2500m,
                    IconKey = "airport_shuttle"
                },
                new VehicleCategory
                {
                    Id = 3,
                    Name = "Heavy",
                    MinWeightKg = 2500m,
                    MaxWeightKg = null,
                    IconKey = "local_shipping"
                }
            );
        }
    }
}
