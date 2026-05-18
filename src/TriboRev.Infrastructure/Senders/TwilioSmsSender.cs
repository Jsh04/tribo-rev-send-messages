using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Twilio.Clients;
using Twilio.Exceptions;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;
using TriboRev.Application.Models;
using TriboRev.Infrastructure.Options;

namespace TriboRev.Infrastructure.Senders;

public sealed class TwilioSmsSender(
    IOptions<MessagingProviderOptions> options,
    ILogger<TwilioSmsSender> logger)
{
    public async Task SendAsync(SmsMessage message, CancellationToken cancellationToken)
    {
        var twilioOptions = options.Value.Twilio;
        ValidateRequiredOptions(twilioOptions);

        ITwilioRestClient client = new TwilioRestClient(
            twilioOptions.AccountSid,
            twilioOptions.AuthToken);

        try
        {
            await MessageResource.CreateAsync(
                    to: new PhoneNumber(message.To),
                    from: new PhoneNumber(twilioOptions.SmsFrom),
                    body: message.Body,
                    client: client)
                .WaitAsync(cancellationToken);
        }
        catch (ApiException ex)
        {
            logger.LogError(
                ex,
                "Falha ao enviar SMS via Twilio para {To}. TwilioCode: {TwilioCode}. Message: {ErrorMessage}",
                message.To,
                ex.Code,
                ex.Message);
            throw;
        }
    }

    private static void ValidateRequiredOptions(TwilioOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.AccountSid))
        {
            throw new InvalidOperationException("Messaging:Twilio:AccountSid nao configurado.");
        }

        if (string.IsNullOrWhiteSpace(options.AuthToken))
        {
            throw new InvalidOperationException("Messaging:Twilio:AuthToken nao configurado.");
        }

        if (string.IsNullOrWhiteSpace(options.SmsFrom))
        {
            throw new InvalidOperationException("Messaging:Twilio:SmsFrom nao configurado.");
        }
    }
}
