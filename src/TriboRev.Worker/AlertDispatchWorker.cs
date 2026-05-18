using Microsoft.Extensions.Options;
using TriboRev.Application.Models;
using TriboRev.Application.UseCases;
using TriboRev.Domain.Entities;
using TriboRev.Domain.Enums;
using TriboRev.Worker.Options;

namespace TriboRev.Worker;

public sealed class AlertDispatchWorker(
    IDispatchAlertUseCase dispatchAlertUseCase,
    IOptions<DispatchJobOptions> jobOptions,
    ILogger<AlertDispatchWorker> logger,
    IHostApplicationLifetime appLifetime)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var options = jobOptions.Value;
        if (options.Recipients.Count == 0)
        {
            logger.LogWarning("Nenhum destinatário foi configurado para o disparo.");
            appLifetime.StopApplication();
            return;
        }

        if (options.RunOnce)
        {
            await RunDispatchAsync(options, stoppingToken);
            appLifetime.StopApplication();
            return;
        }

        var interval = TimeSpan.FromMinutes(Math.Max(1, options.IntervalMinutes));
        using var timer = new PeriodicTimer(interval);

        do
        {
            await RunDispatchAsync(options, stoppingToken);
        } while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task RunDispatchAsync(DispatchJobOptions options, CancellationToken cancellationToken)
    {
        var command = new DispatchAlertCommand(
            options.AlertTitle,
            options.AlertBody,
            options.Recipients.Select(MapRecipient).ToList(),
            ParseChannels(options.Channels));

        var result = await dispatchAlertUseCase.ExecuteAsync(command, cancellationToken);

        logger.LogInformation(
            "Resumo do disparo. Total: {Total}. Sucesso: {Success}. Falhas: {Failure}",
            result.TotalRecipients,
            result.SucceededRecipients,
            result.FailedRecipients);
    }

    private static Recipient MapRecipient(RecipientOptions recipient)
        => new(
            recipient.Name,
            recipient.PhoneNumber,
            recipient.AllowSms,
            recipient.AllowWhatsApp);

    private static IReadOnlyCollection<MessageChannel> ParseChannels(IEnumerable<string> channels)
    {
        var parsed = new List<MessageChannel>();

        foreach (var channel in channels)
        {
            if (Enum.TryParse<MessageChannel>(channel, true, out var value))
            {
                parsed.Add(value);
            }
        }

        return parsed.Count > 0
            ? parsed
            : [MessageChannel.Sms, MessageChannel.WhatsApp];
    }
}
