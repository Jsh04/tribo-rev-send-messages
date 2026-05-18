namespace TriboRev.Worker.Options;

public sealed class RecipientOptions
{
    public string Name { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public bool AllowSms { get; set; } = true;
    public bool AllowWhatsApp { get; set; } = true;
}
