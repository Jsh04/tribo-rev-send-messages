namespace TriboRev.Infrastructure.Options;

public sealed class MessagingProviderOptions
{
    public const string SectionName = "Messaging";
    public string Provider { get; set; } = "Fake";
    public string SmsProvider { get; set; } = string.Empty;
    public string WhatsAppProvider { get; set; } = string.Empty;
    public VonageOptions Vonage { get; set; } = new();
    public EvolutionApiOptions EvolutionApi { get; set; } = new();
}
