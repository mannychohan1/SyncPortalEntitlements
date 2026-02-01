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
    public string FunctionHandler(string input, ILambdaContext context)
    {
        const string service = "SyncPortalEntitlements";
        var env = Environment.GetEnvironmentVariable("env") ?? "unknown";

        using var timer = new ExecutionTimer();

        LambdaLogHelper.LogStart(context, service, env);
            
        return input.ToUpper();
    }

    private static void Log(ILambdaContext context, object payload)
    {
        // One JSON object per line = perfect for CloudWatch Logs Insights
        context.Logger.LogLine(JsonSerializer.Serialize(payload));
    }
}
