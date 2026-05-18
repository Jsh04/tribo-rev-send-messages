using TriboRev.Domain.Entities;
using TriboRev.Domain.Enums;

namespace TriboRev.Application.Models;

public sealed class DispatchMessageResult
{
    public DispatchMessageResult(Recipient recipient)
    {
        Recipient = recipient;
    }

    public Recipient Recipient { get; }
    public List<ChannelDispatchResult> ChannelResults { get; } = [];

    public bool HasFailure => ChannelResults.Any(x => !x.Success);
}

public sealed record ChannelDispatchResult(
    MessageChannel Channel,
    bool Success,
    string? Error = null);
