using Microsoft.Extensions.Logging;
using TriboRev.Application.Contracts;
using TriboRev.Application.Models;
using TriboRev.Domain.Entities;
using TriboRev.Domain.Enums;

namespace TriboRev.Infrastructure.Messaging;

public sealed class MessageDispatcher(
    ISmsSender smsSender,
    IWhatsAppSender whatsAppSender,
    ILogger<MessageDispatcher> logger)
    : IMessageDispatcher
{
    public async Task<DispatchMessageResult> DispatchAsync(
        DispatchMessageRequest request,
        CancellationToken cancellationToken)
    {
        var result = new DispatchMessageResult(request.Recipient);

        foreach (var channel in request.Channels)
        {
            if (!ChannelIsAllowedByRecipient(channel, request.Recipient))
            {
                result.ChannelResults.Add(new ChannelDispatchResult(channel, false, "Canal não autorizado para o destinatário."));
                continue;
            }

            try
            {
                switch (channel)
                {
                    case MessageChannel.Sms:
                        await smsSender.SendAsync(
                            new SmsMessage(request.Recipient.PhoneNumber, request.Body),
                            cancellationToken);
                        result.ChannelResults.Add(new ChannelDispatchResult(channel, true));
                        break;

                    case MessageChannel.WhatsApp:
                        await whatsAppSender.SendAsync(
                            new WhatsAppMessage(request.Recipient.PhoneNumber, request.Body),
                            cancellationToken);
                        result.ChannelResults.Add(new ChannelDispatchResult(channel, true));
                        break;

                    default:
                        result.ChannelResults.Add(new ChannelDispatchResult(channel, false, "Canal não suportado."));
                        break;
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning(
                    ex,
                    "Falha no envio para {RecipientName} no canal {Channel}",
                    request.Recipient.Name,
                    channel);

                result.ChannelResults.Add(new ChannelDispatchResult(channel, false, ex.Message));
            }
        }

        return result;
    }

    private static bool ChannelIsAllowedByRecipient(MessageChannel channel, Recipient recipient)
    {
        return channel switch
        {
            MessageChannel.Sms => recipient.AllowSms,
            MessageChannel.WhatsApp => recipient.AllowWhatsApp,
            _ => false
        };
    }
}
