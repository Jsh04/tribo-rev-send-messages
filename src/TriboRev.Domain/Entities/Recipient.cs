namespace TriboRev.Domain.Entities;

public sealed record Recipient(
    string Name,
    string PhoneNumber,
    bool AllowSms = true,
    bool AllowWhatsApp = true);
