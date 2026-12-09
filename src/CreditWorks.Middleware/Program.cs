using CreditWorks.Middleware;
using CreditWorks.Middleware.Services;
using CreditWorks.Middleware.Workers;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddHostedService<Worker>();
builder.Services.AddHttpClient<CreditWorksApiClient>(client =>
{
    var baseUrl = builder.Configuration["CreditWorksApi:BaseUrl"] ?? throw new InvalidOperationException("CreditWorksApi:BaseUrl configuration is missing.");
    client.BaseAddress = new Uri(baseUrl);  
    client.Timeout = TimeSpan.FromSeconds(90);
});
builder.Services.AddHttpClient<SalesforceAuthService>();
builder.Services.AddHttpClient<SalesforceVehicleService>();
builder.Services.AddScoped<VehicleSyncService>();


if (args.Contains("--test-salesforce-vehicle"))
{
    using var testHost = builder.Build();

    var vehicleApi = testHost.Services
        .GetRequiredService<CreditWorksApiClient>();

    var salesforce = testHost.Services
        .GetRequiredService<SalesforceVehicleService>();

    try
    {
        Console.WriteLine(
            "Retrieving vehicles from CreditWorks API...");

        await salesforce.CheckExternalIdAsync();

        var vehicles = await vehicleApi.GetVehiclesAsync(
            CancellationToken.None);

        var vehicle = vehicles.FirstOrDefault(v => v.Id == 1);

        if (vehicle is null)
        {
            Console.WriteLine("Vehicle ID 1 was not found.");
            return;
        }

        Console.WriteLine(
            $"Found vehicle {vehicle.Id}: " +
            $"{vehicle.Manufacturer.Name}");

        Console.WriteLine(
            "Sending vehicle to Salesforce...");

        await salesforce.UpsertVehicleAsync(vehicle);

        Console.WriteLine(
            "Vehicle synchronized successfully!");
    }
    catch (Exception ex)
    {
        Console.WriteLine(
            $"Synchronization failed: {ex.Message}");
    }

    return;
}

if (args.Contains("--sync-once"))
{
    using var syncHost = builder.Build();

    using var scope = syncHost.Services.CreateScope();

    var syncService = scope.ServiceProvider
        .GetRequiredService<VehicleSyncService>();

    await syncService.SyncAllVehiclesAsync();

    Console.WriteLine("One-time synchronization completed.");
    return;
}

var host = builder.Build();
host.Run();
