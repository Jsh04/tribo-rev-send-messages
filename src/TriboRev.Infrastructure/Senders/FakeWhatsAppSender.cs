using Microsoft.Extensions.Logging;
using TriboRev.Application.Models;

namespace TriboRev.Infrastructure.Senders;

public sealed class FakeWhatsAppSender(ILogger<FakeWhatsAppSender> logger)
{
    public Task SendAsync(WhatsAppMessage message, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "[FAKE WHATSAPP] Enviado para {To}. Conteúdo: {Body}",
            message.To,
            message.Body);

        return Task.CompletedTask;
    }
}
