namespace TriboRev.Infrastructure.Options;

public sealed class TwilioOptions
{
    public string AccountSid { get; set; } = string.Empty;
    public string AuthToken { get; set; } = string.Empty;
    public string SmsFrom { get; set; } = string.Empty;
}
