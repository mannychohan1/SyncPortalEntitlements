using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace SyncPortalEntitlements.Models
{
    public sealed class MySqlDbSecret
    {
        [JsonPropertyName("connectionString")]
        public string ConnectionString { get; set; } = default!;
    }
}