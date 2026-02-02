using Xunit;
using Amazon.Lambda.Core;
using Amazon.Lambda.TestUtilities;

namespace SyncPortalEntitlements.Tests;

public class FunctionTest
{
    [Fact]
    public async Task Function_Returns_Secret_Details()
    {

        // Invoke the lambda function and confirm the string was upper cased.
        var function = new Function();
        var context = new TestLambdaContext();

        var result = await function.FunctionHandler("ignored", context);

        Assert.Contains("Consumer Key:", result);
        Assert.Contains("Integration User Name:", result);
        Assert.Contains("Aud:", result);
    }
}
