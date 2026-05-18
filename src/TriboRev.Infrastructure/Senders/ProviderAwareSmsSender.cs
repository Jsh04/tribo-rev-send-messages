using Microsoft.Extensions.Options;
using TriboRev.Application.Contracts;
using TriboRev.Application.Models;
using TriboRev.Infrastructure.Options;

namespace TriboRev.Infrastructure.Senders;

public sealed class ProviderAwareSmsSender(
    IOptions<MessagingProviderOptions> options,
    FakeSmsSender fakeSender,
    VonageSmsSender vonageSender)
    : ISmsSender
{
    public Task SendAsync(SmsMessage message, CancellationToken cancellationToken)
    {
        var provider = ResolveProvider(options.Value.SmsProvider, options.Value.Provider);

        return provider.Equals("Vonage", StringComparison.OrdinalIgnoreCase)
            ? vonageSender.SendAsync(message, cancellationToken)
            : fakeSender.SendAsync(message, cancellationToken);
    }

    private static string ResolveProvider(string channelProvider, string fallbackProvider)
    {
        return string.IsNullOrWhiteSpace(channelProvider)
            ? fallbackProvider
            : channelProvider;
    }
}
