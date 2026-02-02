using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace SyncPortalEntitlements.Models.Secrets
{
    public sealed class SalesforceJwtSecret
    {
        [JsonPropertyName("consumerKey")]
        public string ConsumerKey { get; init; } = default!;

        [JsonPropertyName("integrationUsername")]
        public string IntegrationUsername { get; init; } = default!;

        [JsonPropertyName("aud")]
        public string Audience { get; init; } = default!;

        [JsonPropertyName("privateKeyPem")]
        public string PrivateKeyPem { get; init; } = default!;
    }
}