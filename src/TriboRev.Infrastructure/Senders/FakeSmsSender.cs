using Microsoft.Extensions.Logging;
using TriboRev.Application.Models;

namespace TriboRev.Infrastructure.Senders;

public sealed class FakeSmsSender(ILogger<FakeSmsSender> logger)
{
    public Task SendAsync(SmsMessage message, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "[FAKE SMS] Enviado para {To}. Conteúdo: {Body}",
            message.To,
            message.Body);

        return Task.CompletedTask;
    }
}
