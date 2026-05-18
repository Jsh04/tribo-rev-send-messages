namespace TriboRev.Worker.Options;

public sealed class DispatchJobOptions
{
    public const string SectionName = "DispatchJob";
    public string AlertTitle { get; set; } = "Alerta";
    public string AlertBody { get; set; } = string.Empty;
    public bool RunOnce { get; set; } = true;
    public int IntervalMinutes { get; set; } = 60;
    public List<string> Channels { get; set; } = ["Sms", "WhatsApp"];
    public List<RecipientOptions> Recipients { get; set; } = [];
}
