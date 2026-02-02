using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SyncPortalEntitlements.Models
{
    public sealed class PortalSubscriptionRecord
    {
        // Standard
        [JsonPropertyName("Id")]
        public string Id { get; set; } = default!;

        [JsonPropertyName("Name")]
        public string Name { get; set; } = default!;

        [JsonPropertyName("OwnerId")]
        public string? OwnerId { get; set; }

        [JsonPropertyName("CreatedById")]
        public string? CreatedById { get; set; }

        [JsonPropertyName("LastModifiedById")]
        public string? LastModifiedById { get; set; }

        [JsonPropertyName("CreatedDate")]
        public DateTime? CreatedDate { get; set; }

        [JsonPropertyName("LastModifiedDate")]
        public DateTime? LastModifiedDate { get; set; }

        // Custom
        [JsonPropertyName("Type__c")]
        public string? Type { get; set; }

        [JsonPropertyName("Accessible__c")]
        public bool? Accessible { get; set; }
    }
}