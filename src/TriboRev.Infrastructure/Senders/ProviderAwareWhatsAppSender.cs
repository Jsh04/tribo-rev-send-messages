using Microsoft.Extensions.Options;
using TriboRev.Application.Contracts;
using TriboRev.Application.Models;
using TriboRev.Infrastructure.Options;

namespace TriboRev.Infrastructure.Senders;

public sealed class ProviderAwareWhatsAppSender(
    IOptions<MessagingProviderOptions> options,
    FakeWhatsAppSender fakeSender,
    EvolutionWhatsAppSender evolutionSender)
    : IWhatsAppSender
{
    public Task SendAsync(WhatsAppMessage message, CancellationToken cancellationToken)
    {
        var provider = ResolveProvider(options.Value.WhatsAppProvider, options.Value.Provider);

        return provider.Equals("Evolution", StringComparison.OrdinalIgnoreCase)
            ? evolutionSender.SendAsync(message, cancellationToken)
            : fakeSender.SendAsync(message, cancellationToken);
    }

    private static string ResolveProvider(string channelProvider, string fallbackProvider)
    {
        return string.IsNullOrWhiteSpace(channelProvider)
            ? fallbackProvider
            : channelProvider;
    }
}
