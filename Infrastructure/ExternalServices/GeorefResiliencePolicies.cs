using Polly;
using Polly.Extensions.Http;

namespace Infrastructure.ExternalServices;

public static class GeorefResiliencePolicies
{
    private static readonly TimeSpan[] RetryDelays =
    [
        TimeSpan.FromMilliseconds(200),
        TimeSpan.FromMilliseconds(500),
        TimeSpan.FromSeconds(1)
    ];

    public static IAsyncPolicy<HttpResponseMessage> CreateCircuitBreakerPolicy()
    {
        return TransientErrors().CircuitBreakerAsync(5, TimeSpan.FromSeconds(30));
    }

    public static IAsyncPolicy<HttpResponseMessage> CreateRetryPolicy()
    {
        return TransientErrors().WaitAndRetryAsync(RetryDelays);
    }

    private static PolicyBuilder<HttpResponseMessage> TransientErrors()
    {
        return HttpPolicyExtensions.HandleTransientHttpError()
            .OrResult(response => (int)response.StatusCode == 429);
    }
}
