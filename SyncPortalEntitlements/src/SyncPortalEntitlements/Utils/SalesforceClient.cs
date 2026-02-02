using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Net.Http.Headers;
using System.Text.Json;
using SyncPortalEntitlements.Models;

namespace SyncPortalEntitlements.Utils
{
    public sealed class SalesforceClient
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };
        
        public SalesforceClient(HttpClient http)
        {
            _http = http;
        }

        public async Task<SalesforceQueryResponse<T>> QueryAsync<T>(
        string instanceUrl,
        string accessToken,
        string soql,
        string apiVersion = "v59.0",
        CancellationToken ct = default)
        {
            var url =
                $"{instanceUrl}/services/data/{apiVersion}/query?q={Uri.EscapeDataString(soql)}";

            using var req = new HttpRequestMessage(HttpMethod.Get, url);
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            using var resp = await _http.SendAsync(req, ct);
            var body = await resp.Content.ReadAsStringAsync(ct);

            if (!resp.IsSuccessStatusCode)
                throw new InvalidOperationException($"Salesforce query failed: {(int)resp.StatusCode} {resp.ReasonPhrase}. Body: {body}");

            var parsed = JsonSerializer.Deserialize<SalesforceQueryResponse<T>>(body, _jsonOptions);
            if (parsed is null) throw new InvalidOperationException("Failed to deserialize Salesforce query response.");

            return parsed;
        }
    }
}