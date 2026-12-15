using Polly;
using Polly.Extensions.Http;

namespace Infrastructure.ExternalServices;

public static class GeorefResiliencePolicies
{
    public static IAsyncPolicy<HttpResponseMessage> CreateCircuitBreakerPolicy(ApiClientConfiguration config)
    {
        return HttpPolicyExtensions.HandleTransientHttpError()
            .OrResult(response => (int)response.StatusCode == 429)
            .CircuitBreakerAsync(
                config.HandledEventsAllowedBeforeBreaking,
                TimeSpan.FromSeconds(config.DurationOfBreakInSeconds));
    }

    public static IAsyncPolicy<HttpResponseMessage> CreateRetryPolicy(ApiClientConfiguration config)
    {
        return HttpPolicyExtensions.HandleTransientHttpError()
            .OrResult(response => (int)response.StatusCode == 429)
            .WaitAndRetryAsync(config.RetryDelays);
    }
}
