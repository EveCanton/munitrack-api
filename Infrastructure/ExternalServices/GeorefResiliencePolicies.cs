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

    public static IAsyncPolicy<HttpResponseMessage> CreateCircuitBreakerPolicy() =>
        TransientErrors().CircuitBreakerAsync(5, TimeSpan.FromSeconds(30));

    public static IAsyncPolicy<HttpResponseMessage> CreateRetryPolicy() =>
        TransientErrors().WaitAndRetryAsync(RetryDelays);

    public static IAsyncPolicy<HttpResponseMessage> CreateTimeoutPolicy() =>
        Policy.TimeoutAsync<HttpResponseMessage>(TimeSpan.FromSeconds(5));

    private static PolicyBuilder<HttpResponseMessage> TransientErrors() =>
        HttpPolicyExtensions.HandleTransientHttpError()
            .OrResult(response => (int)response.StatusCode == 429);
}
