using TriboRev.Application.Models;

namespace TriboRev.Application.UseCases;

public interface IDispatchAlertUseCase
{
    Task<DispatchAlertResult> ExecuteAsync(
        DispatchAlertCommand command,
        CancellationToken cancellationToken);
}
