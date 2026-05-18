using TriboRev.Domain.Entities;
using TriboRev.Domain.Enums;

namespace TriboRev.Application.Models;

public sealed record DispatchAlertCommand(
    string AlertTitle,
    string AlertBody,
    IReadOnlyCollection<Recipient> Recipients,
    IReadOnlyCollection<MessageChannel> Channels);
