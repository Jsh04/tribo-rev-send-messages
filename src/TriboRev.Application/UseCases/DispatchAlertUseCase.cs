using Microsoft.Extensions.Logging;
using TriboRev.Application.Contracts;
using TriboRev.Application.Models;

namespace TriboRev.Application.UseCases;

public sealed class DispatchAlertUseCase(
    IMessageDispatcher dispatcher,
    ILogger<DispatchAlertUseCase> logger)
    : IDispatchAlertUseCase
{
    public async Task<DispatchAlertResult> ExecuteAsync(
        DispatchAlertCommand command,
        CancellationToken cancellationToken)
    {
        var recipientResults = new List<DispatchMessageResult>(command.Recipients.Count);

        foreach (var recipient in command.Recipients)
        {
            var request = new DispatchMessageRequest(
                recipient,
                command.AlertBody,
                command.Channels);

            try
            {
                var result = await dispatcher.DispatchAsync(request, cancellationToken);
                recipientResults.Add(result);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Erro inesperado ao disparar alerta para {RecipientName} ({PhoneNumber})",
                    recipient.Name,
                    recipient.PhoneNumber);

                var failedResult = new DispatchMessageResult(recipient);
                failedResult.ChannelResults.AddRange(
                    command.Channels.Select(channel => new ChannelDispatchResult(channel, false, ex.Message)));

                recipientResults.Add(failedResult);
            }
        }

        var failedRecipients = recipientResults.Count(x => x.HasFailure);
        var succeededRecipients = recipientResults.Count - failedRecipients;

        logger.LogInformation(
            "Disparo concluído. Total: {Total}. Sucesso: {Success}. Falha: {Failure}",
            recipientResults.Count,
            succeededRecipients,
            failedRecipients);

        return new DispatchAlertResult
        {
            TotalRecipients = recipientResults.Count,
            SucceededRecipients = succeededRecipients,
            FailedRecipients = failedRecipients,
            RecipientResults = recipientResults
        };
    }
}
