namespace TriboRev.Application.Models;

public sealed class DispatchAlertResult
{
    public int TotalRecipients { get; init; }
    public int SucceededRecipients { get; init; }
    public int FailedRecipients { get; init; }
    public IReadOnlyCollection<DispatchMessageResult> RecipientResults { get; init; } = [];
}
