using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SyncPortalEntitlements.Services.Secrets
{
    public static class SecretValidator
    {
        public static void RequireNotBlank(string? value, string fieldName, string secretName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException(
                $"Secret '{secretName}' is missing or blank for required field '{fieldName}'.");
    }
    }
}