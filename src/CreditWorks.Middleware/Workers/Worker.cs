
using CreditWorks.Middleware.Services;

namespace CreditWorks.Middleware.Workers;

public sealed class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _configuration;

    public Worker( ILogger<Worker> logger, IServiceScopeFactory scopeFactory, IConfiguration configuration)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync( CancellationToken stoppingToken)
    {
        var intervalSeconds = _configuration.GetValue<int>( "Synchronization:IntervalSeconds", 60);

        if (intervalSeconds <= 0)
        {
            throw new InvalidOperationException(
                "Synchronization interval must be positive.");
        }

        _logger.LogInformation( "CreditWorks Middleware started. " + "Synchronization interval: {Seconds} seconds.", intervalSeconds);

        using var timer = new PeriodicTimer( TimeSpan.FromSeconds(intervalSeconds));

        try
        {
            do
            {
                try
                {
                    // Create a scope for each sync cycle.
                    using var scope = _scopeFactory.CreateScope();

                    var syncService = scope.ServiceProvider.GetRequiredService<VehicleSyncService>();

                    // Retrieve and sync all vehicles to Salesforce.
                    await syncService.SyncAllVehiclesAsync( stoppingToken);
                }
                catch (OperationCanceledException)
                    when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Vehicle synchronization cycle failed.");
                }

            } while (await timer.WaitForNextTickAsync(
                stoppingToken));
        }
        catch (OperationCanceledException)
            when (stoppingToken.IsCancellationRequested)
        {
            // Expected during shutdown.
        }

        _logger.LogInformation( "CreditWorks Middleware stopped.");
    }
}