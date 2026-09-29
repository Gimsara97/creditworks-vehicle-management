using System;
using System.Collections.Generic;
using System.Text;
using CreditWorks.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace CreditWorks.Infrastructure.Data.Configurations
{
    // Represents the configuration for the Manufacturer entity.
    public class ManufacturerConfiguration : IEntityTypeConfiguration<Manufacturer>
    {
        public void Configure(EntityTypeBuilder<Manufacturer> builder)
        {
            // Configures the Manufacturer entity to map to the "Manufacturers" table in the database.
            builder.ToTable("Manufacturers");
            // Configures the primary key for the Manufacturer entity.
            builder.HasKey(x => x.Id);
            // Configures the Name property of the Manufacturer entity with a maximum length of 100 characters and makes it required.
            builder.Property(x => x.Name)
                .HasMaxLength(100)
                .IsRequired();
            // Configures a unique index on the Name property of the Manufacturer entity.
            builder.HasIndex(x => x.Name)
                .IsUnique();
            // Seeds initial data for the Manufacturer entity with predefined manufacturers.
            builder.HasData(
                new Manufacturer
                {
                    Id = 1,
                    Name = "Mazda"
                },
                new Manufacturer
                {
                    Id = 2,
                    Name = "Mercedes"
                },
                new Manufacturer
                {
                    Id = 3,
                    Name = "Honda"
                },
                new Manufacturer
                {
                    Id = 4,
                    Name = "Ferrari"
                },
                new Manufacturer
                {
                    Id = 5,
                    Name = "Toyota"
                }
            );
        }
    }
}
