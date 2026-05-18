namespace TriboRev.Infrastructure.Options;

public sealed class EvolutionApiOptions
{
    public string BaseUrl { get; set; } = "http://localhost:8080";
    public string ApiKey { get; set; } = string.Empty;
    public string Instance { get; set; } = string.Empty;
}
