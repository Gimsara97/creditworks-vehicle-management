using CreditWorks.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CreditWorks.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext( DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // Gets the DbSet for Vehicles.
        public DbSet<Vehicle> Vehicles => Set<Vehicle>();
        // Gets the DbSet for Manufacturers.
        public DbSet<Manufacturer> Manufacturers => Set<Manufacturer>();
        // Gets the DbSet for VehicleCategories.
        public DbSet<VehicleCategory> VehicleCategories => Set<VehicleCategory>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(ApplicationDbContext).Assembly);
        }
    }
}
