using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Amazon.Lambda.Core;
using System.Text.Json;

namespace SyncPortalEntitlements.Logging
{
    public static class LambdaLogHelper
    {
        public static void LogStart(
            ILambdaContext context,
            string service,
            string env)
        {
            Log(context, new
            {
                service,
                env,
                runId = context.AwsRequestId,
                @event = "start",
                timestampUtc = DateTime.UtcNow.ToString("o")
            });
        }

        public static void LogCounts(
            ILambdaContext context,
            string service,
            string env,
            int salesforceRecords,
            int dbTotalBefore,
            int dbInserted,
            int dbUpdated,
            int dbSkipped)
        {
            Log(context, new
            {
                service,
                env,
                runId = context.AwsRequestId,
                @event = "counts",
                salesforceRecords,
                dbTotalBefore,
                dbInserted,
                dbUpdated,
                dbSkipped
            });
        }

        public static void LogSuccess(
            ILambdaContext context,
            string service,
            string env,
            long durationMs)
        {
            Log(context, new
            {
                service,
                env,
                runId = context.AwsRequestId,
                @event = "end",
                status = "success",
                durationMs
            });
        }

        public static void LogFailure(
            ILambdaContext context,
            string service,
            string env,
            Exception ex,
            long durationMs)
        {
            Log(context, new
            {
                service,
                env,
                runId = context.AwsRequestId,
                @event = "fail",
                status = "failure",
                durationMs,
                errorType = ex.GetType().FullName,
                errorMessage = ex.Message,
                stackTrace = ex.StackTrace
            });
        }

        private static void Log(ILambdaContext context, object payload)
        {
            context.Logger.LogLine(JsonSerializer.Serialize(payload));
        }
    }
}