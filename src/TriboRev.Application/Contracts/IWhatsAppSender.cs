using TriboRev.Application.Models;

namespace TriboRev.Application.Contracts;

public interface IWhatsAppSender
{
    Task SendAsync(WhatsAppMessage message, CancellationToken cancellationToken);
}
