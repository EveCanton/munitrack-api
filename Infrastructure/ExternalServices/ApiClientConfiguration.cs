namespace Infrastructure.ExternalServices;

public class ApiClientConfiguration
{
    public TimeSpan[] RetryDelays { get; set; } = [];
    public int HandledEventsAllowedBeforeBreaking { get; set; }
    public int DurationOfBreakInSeconds { get; set; }
}
