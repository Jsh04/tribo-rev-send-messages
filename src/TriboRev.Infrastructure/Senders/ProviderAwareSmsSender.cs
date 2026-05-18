using Microsoft.Extensions.Options;
using TriboRev.Application.Contracts;
using TriboRev.Application.Models;
using TriboRev.Infrastructure.Options;

namespace TriboRev.Infrastructure.Senders;

public sealed class ProviderAwareSmsSender(
    IOptions<MessagingProviderOptions> options,
    FakeSmsSender fakeSender,
    TwilioSmsSender twilioSender,
    VonageSmsSender vonageSender)
    : ISmsSender
{
    public Task SendAsync(SmsMessage message, CancellationToken cancellationToken)
    {
        var provider = ResolveProvider(options.Value.SmsProvider, options.Value.Provider);

        if (provider.Equals("Twilio", StringComparison.OrdinalIgnoreCase))
        {
            return twilioSender.SendAsync(message, cancellationToken);
        }

        if (provider.Equals("Vonage", StringComparison.OrdinalIgnoreCase))
        {
            return vonageSender.SendAsync(message, cancellationToken);
        }

        return fakeSender.SendAsync(message, cancellationToken);
    }

    private static string ResolveProvider(string channelProvider, string fallbackProvider)
    {
        return string.IsNullOrWhiteSpace(channelProvider)
            ? fallbackProvider
            : channelProvider;
    }
}
