using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TriboRev.Application.Models;
using TriboRev.Infrastructure.Options;

namespace TriboRev.Infrastructure.Senders;

public sealed class EvolutionWhatsAppSender(
    HttpClient httpClient,
    IOptions<MessagingProviderOptions> options,
    ILogger<EvolutionWhatsAppSender> logger)
{
    public async Task SendAsync(WhatsAppMessage message, CancellationToken cancellationToken)
    {
        var evolutionOptions = options.Value.EvolutionApi;
        ValidateRequiredOptions(evolutionOptions);

        httpClient.BaseAddress = new Uri(evolutionOptions.BaseUrl);
        httpClient.DefaultRequestHeaders.Remove("apikey");
        httpClient.DefaultRequestHeaders.Add("apikey", evolutionOptions.ApiKey);

        var endpoint = $"/message/sendText/{evolutionOptions.Instance}";
        var payload = new EvolutionSendTextRequest(
            NormalizeNumber(message.To),
            message.Body);

        using var response = await httpClient.PostAsJsonAsync(endpoint, payload, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var rawError = await response.Content.ReadAsStringAsync(cancellationToken);
            logger.LogError(
                "Falha ao enviar WhatsApp via Evolution para {To}. HttpStatus: {StatusCode}. Response: {Response}",
                message.To,
                (int)response.StatusCode,
                rawError);
            throw new InvalidOperationException($"Falha no envio WhatsApp via Evolution. HTTP {(int)response.StatusCode}.");
        }
    }

    private static string NormalizeNumber(string value)
    {
        var digitsOnly = new string(value.Where(char.IsDigit).ToArray());

        if (string.IsNullOrWhiteSpace(digitsOnly))
        {
            throw new InvalidOperationException("Numero de WhatsApp invalido.");
        }

        return digitsOnly;
    }

    private static void ValidateRequiredOptions(EvolutionApiOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.ApiKey))
        {
            throw new InvalidOperationException("Messaging:EvolutionApi:ApiKey nao configurado.");
        }

        if (string.IsNullOrWhiteSpace(options.Instance))
        {
            throw new InvalidOperationException("Messaging:EvolutionApi:Instance nao configurado.");
        }
    }

    private sealed record EvolutionSendTextRequest(string Number, string Text);
}
