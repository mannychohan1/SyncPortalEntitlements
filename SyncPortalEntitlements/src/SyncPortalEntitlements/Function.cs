using System.Diagnostics;
using System.Text.Json;
using Amazon.Lambda.Core;
using SyncPortalEntitlements.Logging;
using SyncPortalEntitlements.Utils;
using SyncPortalEntitlements.Models.Secrets;
using SyncPortalEntitlements.Services.Secrets;
using System.Security.Cryptography.X509Certificates;
using SyncPortalEntitlements.Models;

// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace SyncPortalEntitlements;

public class Function
{
    
     private static readonly ISecretProvider<SalesforceJwtSecret> _sfSecretProvider =
        new AwsJsonSecretProvider<SalesforceJwtSecret>(
            validate: (secret, secretName) =>
            {
                SecretValidator.RequireNotBlank(secret.ConsumerKey, "consumerKey", secretName);
                SecretValidator.RequireNotBlank(secret.IntegrationUsername, "integrationUsername", secretName);
                SecretValidator.RequireNotBlank(secret.Audience, "aud", secretName);
                SecretValidator.RequireNotBlank(secret.PrivateKeyPem, "privateKeyPem", secretName);
            });

    public async Task<string> FunctionHandler(string input, ILambdaContext context)
    {
        const string service = "SyncPortalEntitlements";
        var env = Environment.GetEnvironmentVariable("ENV") ?? "unknown";

        using var timer = new ExecutionTimer();

        LambdaLogHelper.LogStart(context, service, env);

        try
        {    
            LambdaLogHelper.LogSuccess(
                    context,
                    service,
                    env,
                    timer.ElapsedMilliseconds);
            
            var secretName = Environment.GetEnvironmentVariable("SF_JWT_SECRET_NAME");
        
            if (string.IsNullOrWhiteSpace(secretName))
            {
                throw new Exception("Missing Salesforce configuration in Secrets Manager");
            }

            var sfSecret = await _sfSecretProvider.GetAsync(secretName);

            var consumerKey = sfSecret.ConsumerKey;
            var integrationUsername = sfSecret.IntegrationUsername;
            var aud = sfSecret.Audience;
            var privateKeyPem = sfSecret.PrivateKeyPem;

            var assertion = SalesforceJwt.CreateAssertion(consumerKey, integrationUsername, aud, privateKeyPem);

             // 3) Exchange for token
            var token = await SalesforceAuth.GetAccessTokenAsync(aud, assertion); 

            var httpClient = new HttpClient(); // ideally static/singleton in Lambda
            var sf = new SalesforceClient(httpClient);
            var soql = "SELECT Id, Name, Accessible__c FROM PortalSubscriptions__c LIMIT 5";
            var queryResult = await sf.QueryAsync<PortalSubscriptionRecord>(
                token.instance_url,
                token.access_token,
                soql,
                apiVersion: "v59.0");

            var firstRecord = queryResult.records.FirstOrDefault();

            LambdaLogHelper.LogSuccess(context, service, env, timer.ElapsedMilliseconds);

            //OPEN DB CONNECTION
            await using var conn = await DbConnectionProvider.OpenAsync();
            var dbOk = true;

            var result = string.Format(
                "Salesforce Query OK. Consumer Key: {0}, Integration User Name: {1}, Aud: {2}, privateKeyPem: {3}, assertion: {4}, token = {5}, totalSize={6}, returned={7}, firstRecordName={8}, firstRecordAccessible={9}, DBConnected={10},",
                consumerKey,
                integrationUsername,
                aud,
                privateKeyPem,
                assertion,
                token.access_token,
                queryResult.totalSize,
                queryResult.records.Count,
                firstRecord?.Name ?? "n/a",
                firstRecord?.Accessible?.ToString() ?? "n/a",
                dbOk
                );

            return result;
        }
        catch(Exception ex)
        {
           LambdaLogHelper.LogFailure(
                    context,
                    service,
                    env,
                    ex,
                    timer.ElapsedMilliseconds);

                throw; // critical: mark Lambda invocation as failed 
        }
    }

    private static void Log(ILambdaContext context, object payload)
    {
        // One JSON object per line = perfect for CloudWatch Logs Insights
        context.Logger.LogLine(JsonSerializer.Serialize(payload));
    }
}
