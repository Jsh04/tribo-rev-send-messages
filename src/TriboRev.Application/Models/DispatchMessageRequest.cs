using TriboRev.Domain.Entities;
using TriboRev.Domain.Enums;

namespace TriboRev.Application.Models;

public sealed record DispatchMessageRequest(
    Recipient Recipient,
    string Body,
    IReadOnlyCollection<MessageChannel> Channels);
