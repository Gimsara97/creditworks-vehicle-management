using CreditWorks.Middleware.Models;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
namespace CreditWorks.Middleware.Services
{
    public sealed class SalesforceVehicleService
    {
        private readonly HttpClient _httpClient;
        private readonly SalesforceAuthService _authService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<SalesforceVehicleService> _logger;

        public SalesforceVehicleService( HttpClient httpClient, SalesforceAuthService authService, IConfiguration configuration, ILogger<SalesforceVehicleService> logger)
        {
            _httpClient = httpClient;
            _authService = authService;
            _configuration = configuration;
            _logger = logger;
        }


        public async Task CheckExternalIdAsync(
            CancellationToken cancellationToken = default)
        {
            var token = await _authService.AuthenticateAsync(
                cancellationToken);

            var version =
                _configuration["Salesforce:ApiVersion"] ?? "v66.0";

            var url =
                $"{token.InstanceUrl.TrimEnd('/')}" +
                $"/services/data/{version}/sobjects/Vehiclee__c/describe";

            using var request = new HttpRequestMessage(
                HttpMethod.Get, url);

            request.Headers.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer", token.AccessToken);

            using var response = await _httpClient.SendAsync(
                request, cancellationToken);

            response.EnsureSuccessStatusCode();

            using var document = await JsonDocument.ParseAsync(
                await response.Content.ReadAsStreamAsync(
                    cancellationToken),
                cancellationToken: cancellationToken);

            var fields = document.RootElement
                .GetProperty("fields")
                .EnumerateArray();

            Console.WriteLine("\n=== SALESFORCE VEHICLE FIELDS ===");

            foreach (var field in fields)
            {
                var name = field.GetProperty("name").GetString();
                var label = field.GetProperty("label").GetString();
                var externalId = field.GetProperty("externalId");
                var unique = field.GetProperty("unique");
                var createable = field.GetProperty("createable");
                var updateable = field.GetProperty("updateable");

                Console.WriteLine(
                    $"Label: {label} | " +
                    $"API Name: {name} | " +
                    $"External ID: {externalId} | " +
                    $"Unique: {unique} | " +
                    $"Createable: {createable} | " +
                    $"Updateable: {updateable}");
            }

            Console.WriteLine("=== END OF FIELDS ===\n");
        }


        public async Task UpsertVehicleAsync(VehicleDto vehicle, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(vehicle);

            // 1. Authenticate with Salesforce.
            var token = await _authService.AuthenticateAsync(cancellationToken);

            // 2. Retrieve the API version.
            var apiVersion = _configuration["Salesforce:ApiVersion"] ?? "v66.0";

            // 3. Create the Salesforce upsert URL.
            var externalId = Uri.EscapeDataString(vehicle.Id.ToString(System.Globalization.CultureInfo.InvariantCulture));

            var url =
                $"{token.InstanceUrl.TrimEnd('/')}" +
                $"/services/data/{apiVersion}" +
                "/sobjects/Vehiclee__c" +
                $"/External_Vehicle_ID__c/{externalId}";

            // 4. Map CreditWorks properties to Salesforce fields.

            var payload = new
            {
                Name = $"Vehicle-{vehicle.Id}",

                Owner_Name__c = vehicle.OwnerName,

                Manufacturer__c = vehicle.Manufacturer.Name,

                Manufacture_Year__c = vehicle.YearOfManufacture,

                Weight__c = vehicle.WeightKg,

                Category__c = vehicle.Category.Name
            };


            // 5. Create the HTTP PATCH request.
            using var request = new HttpRequestMessage(HttpMethod.Patch, url);

            request.Headers.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    token.AccessToken);

            request.Content = JsonContent.Create(payload);

            // 6. Send the request.
            using var response = await _httpClient.SendAsync(request, cancellationToken);

            // 7. Handle errors.
            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content
                    .ReadAsStringAsync(cancellationToken);

                _logger.LogError(
                    "Vehicle {VehicleId} sync failed. HTTP {StatusCode}",
                    vehicle.Id,
                    (int)response.StatusCode);

                throw new HttpRequestException(
                    $"Salesforce upsert failed for vehicle " +
                    $"{vehicle.Id}. HTTP {(int)response.StatusCode}. " +
                    $"Details: {errorBody}");
            }

            // 8. Report successful synchronization.
            var operation =
                response.StatusCode == HttpStatusCode.Created
                    ? "created"
                    : "updated";

            _logger.LogInformation(
                "Salesforce vehicle {VehicleId} {Operation} successfully.",
                vehicle.Id,
                operation);
        }
    }
}
