namespace TriboRev.Infrastructure.Options;

public sealed class VonageOptions
{
    public string BaseUrl { get; set; } = "https://rest.nexmo.com";
    public string WhatsAppBaseUrl { get; set; } = "https://messages-sandbox.nexmo.com";
    public string ApiKey { get; set; } = string.Empty;
    public string ApiSecret { get; set; } = string.Empty;
    public string SmsFrom { get; set; } = string.Empty;
    public string WhatsAppFrom { get; set; } = string.Empty;
}
