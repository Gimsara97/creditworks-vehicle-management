using CreditWorks.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace CreditWorks.Infrastructure.Data.Configurations
{
    // Represents the configuration for the Vehicle entity.
    public class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
    {
        public void Configure(EntityTypeBuilder<Vehicle> builder)
        {
            // Configures the Vehicle entity to map to the "Vehicles" table in the database.
            builder.ToTable("Vehicles");
            // Configures the primary key for the Vehicle entity.
            builder.HasKey(x => x.Id);
            // Configures the OwnerName property with a maximum length of 150 characters and makes it required.
            builder.Property(x => x.OwnerName)
                .HasMaxLength(150)
                .IsRequired();
            // Configures the ManufacturerId property and makes it required.
            builder.Property(x => x.YearOfManufacture)
                .IsRequired();
            // Configures the WeightKg property with a precision of 10 and scale of 2, and makes it required.
            builder.Property(x => x.WeightKg)
                .HasPrecision(10, 2)
                .IsRequired();
            // Configures the CreatedAtUtc property and makes it required.
            builder.Property(x => x.CreatedAtUtc)
                .IsRequired();
            // Configures the relationship between Vehicle and Manufacturer entities,
            // specifying that a Vehicle has one Manufacturer and a Manufacturer can have many Vehicles.
            // It also sets the foreign key and restricts deletion of a Manufacturer if there are associated Vehicles.
            builder.HasOne(x => x.Manufacturer)
                .WithMany(x => x.Vehicles)
                .HasForeignKey(x => x.ManufacturerId)
                .OnDelete(DeleteBehavior.Restrict);
            // Configures a check constraint on the WeightKg property to ensure it is positive.
            builder.ToTable(
                table => table.HasCheckConstraint(
                    "CK_Vehicles_WeightKg_Positive",
                    "[WeightKg] > 0"));
        }
    }
}
