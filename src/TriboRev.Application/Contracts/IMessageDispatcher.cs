using TriboRev.Application.Models;

namespace TriboRev.Application.Contracts;

public interface IMessageDispatcher
{
    Task<DispatchMessageResult> DispatchAsync(
        DispatchMessageRequest request,
        CancellationToken cancellationToken);
}
