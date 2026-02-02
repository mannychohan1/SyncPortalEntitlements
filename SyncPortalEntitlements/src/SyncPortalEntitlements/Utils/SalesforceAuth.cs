using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.Json;

namespace SyncPortalEntitlements.Utils
{
public static class SalesforceAuth
{
    public static async Task<SalesforceTokenResponse> GetAccessTokenAsync(string aud, string assertion)
    {
        if (string.IsNullOrWhiteSpace(aud))
            throw new ArgumentException("aud is required.", nameof(aud));

        if (string.IsNullOrWhiteSpace(assertion))
            throw new ArgumentException("assertion is required.", nameof(assertion));

        using var http = new HttpClient();

        var tokenUrl = $"{aud.TrimEnd('/')}/services/oauth2/token";

        using var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"] = "urn:ietf:params:oauth:grant-type:jwt-bearer",
            ["assertion"]  = assertion
        });

        using var resp = await http.PostAsync(tokenUrl, form);
        var body = await resp.Content.ReadAsStringAsync();

        if (!resp.IsSuccessStatusCode)
        {
            // Salesforce returns useful JSON error details in body.
            throw new Exception(
                $"Salesforce token request failed. Status={(int)resp.StatusCode} {resp.ReasonPhrase}. Body={body}");
        }

        var token = JsonSerializer.Deserialize<SalesforceTokenResponse>(body, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        return token ?? throw new Exception("Salesforce token response deserialized to null.");
    }
}

public sealed class SalesforceTokenResponse
{
    public string access_token { get; set; } = "";
    public string instance_url { get; set; } = "";
    public string token_type { get; set; } = "";
    public string id { get; set; } = "";
    public string issued_at { get; set; } = "";
    public string signature { get; set; } = "";
}

}