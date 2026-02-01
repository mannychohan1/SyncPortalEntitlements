using System.Diagnostics;
using System.Text.Json;
using Amazon.Lambda.Core;
using SyncPortalEntitlements.Logging;
using SyncPortalEntitlements.Utils;

// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace SyncPortalEntitlements;

public class Function
{
    
    /// <summary>
    /// A simple function that takes a string and does a ToUpper
    /// </summary>
    /// <param name="input">The event for the Lambda function handler to process.</param>
    /// <param name="context">The ILambdaContext that provides methods for logging and describing the Lambda environment.</param>
    /// <returns></returns>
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
                throw new Exception("Missing Salesforce environment variables");
            }

            var secretJson = await Utils.SecretLoader.GetSecretAsync(secretName);

            using var doc = JsonDocument.Parse(secretJson);
            var root = doc.RootElement;

            var consumerKey = root.GetProperty("consumerKey").GetString();
            var integrationUsername = root.GetProperty("integrationUsername").GetString();
            var aud = root.GetProperty("aud").GetString();
            var privateKeyPem = root.GetProperty("privateKeyPem").GetString();

            return input.ToUpper();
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
