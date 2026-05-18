using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TriboRev.Application.Contracts;
using TriboRev.Infrastructure.Messaging;
using TriboRev.Infrastructure.Options;
using TriboRev.Infrastructure.Senders;

namespace TriboRev.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<MessagingProviderOptions>(
            configuration.GetSection(MessagingProviderOptions.SectionName));

        services.AddTransient<FakeSmsSender>();
        services.AddTransient<FakeWhatsAppSender>();
        services.AddTransient<TwilioSmsSender>();
        services.AddHttpClient<VonageSmsSender>();
        services.AddHttpClient<VonageWhatsAppSender>();
        services.AddTransient<ISmsSender, ProviderAwareSmsSender>();
        services.AddTransient<IWhatsAppSender, ProviderAwareWhatsAppSender>();
        services.AddTransient<IMessageDispatcher, MessageDispatcher>();

        return services;
    }
}
