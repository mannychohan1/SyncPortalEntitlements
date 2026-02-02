using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using SyncPortalEntitlements.Utils;

namespace SyncPortalEntitlements.Services.Secrets
{
    public class AwsJsonSecretProvider<TSecret>: ISecretProvider<TSecret>
    {
        private readonly JsonSerializerOptions _jsonOptions;
        private readonly Action<TSecret, string>? _validate;

         public AwsJsonSecretProvider(JsonSerializerOptions? jsonOptions = null,Action<TSecret, string>? validate = null)
        {
            _jsonOptions = jsonOptions ?? new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            // Optional validation hook (recommended)
            _validate = validate;
        }

        public async Task<TSecret> GetAsync(string secretName, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(secretName))
            throw new ArgumentException("Secret name must be provided.", nameof(secretName));

            // AWS call (your existing utility)
            var json = await SecretLoader.GetSecretAsync(secretName);

            var secret = JsonSerializer.Deserialize<TSecret>(json, _jsonOptions);
            if (secret is null)
                throw new InvalidOperationException(
                    $"Secret '{secretName}' could not be deserialized into {typeof(TSecret).Name}.");

            _validate?.Invoke(secret, secretName);

            return secret;
        }
    }
}