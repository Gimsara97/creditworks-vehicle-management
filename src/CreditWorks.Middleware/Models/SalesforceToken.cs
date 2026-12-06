using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace CreditWorks.Middleware.Models
{
    public sealed class SalesforceToken
    {
        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; } = "";

        [JsonPropertyName("instance_url")]
        public string InstanceUrl { get; set; } = "";

        [JsonPropertyName("token_type")]
        public string TokenType { get; set; } = "";
    }
}
