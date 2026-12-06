using CreditWorks.Middleware.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CreditWorks.Middleware.Services
{
    public sealed class SalesforceAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public SalesforceAuthService( HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<SalesforceToken> AuthenticateAsync( CancellationToken cancellationToken = default)
        {
            var loginUrl = _configuration["Salesforce:LoginUrl"];

            var clientId = _configuration["Salesforce:ClientId"];

            var clientSecret = _configuration["Salesforce:ClientSecret"];

            if (string.IsNullOrWhiteSpace(loginUrl) || string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
            {
                throw new InvalidOperationException( "Salesforce configuration is incomplete.");
            }

            var tokenUrl = $"{loginUrl.TrimEnd('/')}/services/oauth2/token";

            using var request = new HttpRequestMessage( HttpMethod.Post, tokenUrl);

            request.Content = new FormUrlEncodedContent(
                new Dictionary<string, string>
                {
                    ["grant_type"] = "client_credentials",
                    ["client_id"] = clientId,
                    ["client_secret"] = clientSecret
                });

            using var response = await _httpClient.SendAsync( request, cancellationToken);

            // Avoid logging raw OAuth responses or secrets.
            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Salesforce authentication failed. " +
                    $"HTTP status: {(int)response.StatusCode}");
            }

            var token = await response.Content
                .ReadFromJsonAsync<SalesforceToken>(
                    cancellationToken: cancellationToken);

            if (token is null ||
                string.IsNullOrWhiteSpace(token.AccessToken) ||
                string.IsNullOrWhiteSpace(token.InstanceUrl) ||
                !string.Equals(
                    token.TokenType,
                    "Bearer",
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Salesforce returned an invalid token response.");
            }

            if (!Uri.TryCreate(
                token.InstanceUrl,
                UriKind.Absolute,
                out var instanceUri) ||
                instanceUri.Scheme != Uri.UriSchemeHttps)
            {
                throw new InvalidOperationException(
                    "Salesforce returned an invalid instance URL.");
            }

            return token;
        }
    }
}
