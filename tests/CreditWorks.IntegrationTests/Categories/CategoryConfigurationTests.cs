using CreditWorks.Core.DTOs.Categories;
using CreditWorks.Core.DTOs.Vehicles;
using CreditWorks.IntegrationTests.Infrastructure;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace CreditWorks.IntegrationTests.Categories
{
    public class CategoryConfigurationTests : IClassFixture<CreditWorksWebApplicationFactory>, IAsyncLifetime
    {
        private readonly CreditWorksWebApplicationFactory _factory;
        private HttpClient _client = null!;

        public CategoryConfigurationTests( CreditWorksWebApplicationFactory factory)
        {
            _factory = factory;
        }

        public async Task InitializeAsync()
        {
            await _factory.ResetDatabaseAsync();
            _client = _factory.CreateClient();
        }

        public Task DisposeAsync()
        {
            _client.Dispose();
            return Task.CompletedTask;
        }

        // Test to verify that updating the category configuration changes the existing vehicle category based on weight.
        [Fact]
        public async Task UpdatingCategoryConfiguration_ChangesExistingVehicleCategory()
        {
            // Arrange
            var vehicleRequest = new CreateVehicleRequest
            {
                OwnerName = "Integration Test Owner",
                ManufacturerId = 1,
                YearOfManufacture = 2022,
                WeightKg = 2200m
            };

            var createResponse =
                await _client.PostAsJsonAsync(
                    "/api/vehicles",
                    vehicleRequest);

            createResponse.EnsureSuccessStatusCode();

            var createdVehicle =
                await createResponse.Content
                    .ReadFromJsonAsync<VehicleResponse>();

            Assert.NotNull(createdVehicle);
            Assert.Equal(
                "Medium",
                createdVehicle.Category.Name);

            var configuration =
                new[]
                {
                new CategoryConfigurationItemRequest
                {
                    Id = 1,
                    Name = "Light",
                    MinWeightKg = 0m,
                    MaxWeightKg = 500m,
                    IconKey = "directions_car"
                },
                new CategoryConfigurationItemRequest
                {
                    Id = 2,
                    Name = "Medium",
                    MinWeightKg = 500m,
                    MaxWeightKg = 2000m,
                    IconKey = "airport_shuttle"
                },
                new CategoryConfigurationItemRequest
                {
                    Id = 3,
                    Name = "Heavy",
                    MinWeightKg = 2000m,
                    MaxWeightKg = null,
                    IconKey = "local_shipping"
                }
                };

            // Act
            var updateResponse =
                await _client.PutAsJsonAsync( "/api/categories/configuration",configuration);

            updateResponse.EnsureSuccessStatusCode();

            var vehicleAfterChange =
                await _client.GetFromJsonAsync<VehicleResponse>($"/api/vehicles/{createdVehicle.Id}");

            // Assert
            Assert.NotNull(vehicleAfterChange);

            Assert.Equal( 2200m, vehicleAfterChange.WeightKg);

            Assert.Equal( "Heavy", vehicleAfterChange.Category.Name);
        }
    }
}
