using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using MySqlConnector;
using SyncPortalEntitlements.Models;
namespace SyncPortalEntitlements.Utils
{
    public static  class DbConnectionProvider
    {
        public static async Task<MySqlConnection> OpenAsync(CancellationToken ct = default)
        {
            var secretName = Environment.GetEnvironmentVariable("DB_CONN_SECRET_NAME");
            if (string.IsNullOrWhiteSpace(secretName))
                throw new InvalidOperationException("Missing env var 'DB_CONN_SECRET_NAME'.");

            var json = await SecretLoader.GetSecretAsync(secretName);

            var secret = JsonSerializer.Deserialize<MySqlDbSecret>(json);
            if (secret is null || string.IsNullOrWhiteSpace(secret.ConnectionString))
                throw new InvalidOperationException($"Secret '{secretName}' does not contain a valid 'connectionString'.");

            var conn = new MySqlConnection(secret.ConnectionString);
            await conn.OpenAsync(ct);

            return conn;
        }
    }
}