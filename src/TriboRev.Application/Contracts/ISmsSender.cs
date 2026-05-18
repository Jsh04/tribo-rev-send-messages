using TriboRev.Application.Models;

namespace TriboRev.Application.Contracts;

public interface ISmsSender
{
    Task SendAsync(SmsMessage message, CancellationToken cancellationToken);
}
