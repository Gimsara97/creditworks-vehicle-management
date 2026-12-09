using System;
using System.Collections.Generic;
using System.Text;

namespace CreditWorks.Middleware.Services
{
    public sealed class VehicleSyncService
    {
        private readonly CreditWorksApiClient _vehicleApi;
        private readonly SalesforceVehicleService _salesforce;
        private readonly ILogger<VehicleSyncService> _logger;

        public VehicleSyncService( CreditWorksApiClient vehicleApi, SalesforceVehicleService salesforce, ILogger<VehicleSyncService> logger)
        {
            _vehicleApi = vehicleApi;
            _salesforce = salesforce;
            _logger = logger;
        }

        public async Task SyncAllVehiclesAsync( CancellationToken cancellationToken = default)
        {
            _logger.LogInformation(  "Starting vehicle synchronization...");

            // Step 1: Retrieve vehicles from CreditWorks API
            var vehicles = await _vehicleApi.GetVehiclesAsync( cancellationToken);

            _logger.LogInformation( "Retrieved {Count} vehicles from CreditWorks.", vehicles.Count);

            int successCount = 0;
            int failedCount = 0;

            // Step 2: Synchronize each vehicle
            foreach (var vehicle in vehicles)
            {
                cancellationToken.ThrowIfCancellationRequested();

                try
                {
                    await _salesforce.UpsertVehicleAsync( vehicle, cancellationToken);

                    successCount++;
                }
                catch (OperationCanceledException)
                    when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    failedCount++;

                    _logger.LogError( ex, "Failed to synchronize vehicle {VehicleId}", vehicle.Id);
                }
            }

            // Step 3: Log summary
            _logger.LogInformation(  "Synchronization completed. " + "Successful: {Success}, Failed: {Failed}", successCount, failedCount);

            if (failedCount > 0)
            {
                throw new InvalidOperationException(
                    $"Vehicle synchronization failed for {failedCount} of {vehicles.Count} vehicles.");
            }

        }
    }
}
