using CreditWorks.Middleware.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CreditWorks.Middleware.Services
{
    public class CreditWorksApiClient
    {
        private readonly HttpClient _httpClient;

        public CreditWorksApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<VehicleDto>> GetVehiclesAsync(CancellationToken cancellationToken = default)
        {
            var response = await _httpClient.GetFromJsonAsync<List<VehicleDto>>("api/vehicles", cancellationToken);
            return response ?? new List<VehicleDto>();
        }
    }
}
