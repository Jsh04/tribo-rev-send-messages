using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TriboRev.Application.Models;
using TriboRev.Infrastructure.Options;

namespace TriboRev.Infrastructure.Senders;

public sealed class VonageWhatsAppSender(
    HttpClient httpClient,
    IOptions<MessagingProviderOptions> options,
    ILogger<VonageWhatsAppSender> logger)
{
    public async Task SendAsync(WhatsAppMessage message, CancellationToken cancellationToken)
    {
        var vonageOptions = options.Value.Vonage;
        ValidateRequiredOptions(vonageOptions);

        httpClient.BaseAddress = new Uri(vonageOptions.WhatsAppBaseUrl);

        var authBytes = Encoding.UTF8.GetBytes($"{vonageOptions.ApiKey}:{vonageOptions.ApiSecret}");
        var authValue = Convert.ToBase64String(authBytes);
        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authValue);
        httpClient.DefaultRequestHeaders.Accept.Clear();
        httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        var payload = new
        {
            from = vonageOptions.WhatsAppFrom,
            to = NormalizeNumber(message.To),
            message_type = "text",
            text = message.Body,
            channel = "whatsapp"
        };

        using var response = await httpClient.PostAsJsonAsync("/v1/messages", payload, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var rawError = await response.Content.ReadAsStringAsync(cancellationToken);
            logger.LogError(
                "Falha ao enviar WhatsApp via Vonage para {To}. HttpStatus: {StatusCode}. Response: {Response}",
                message.To,
                (int)response.StatusCode,
                rawError);
            throw new InvalidOperationException($"Falha no envio WhatsApp via Vonage. HTTP {(int)response.StatusCode}.");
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

    private static void ValidateRequiredOptions(VonageOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.ApiKey))
        {
            throw new InvalidOperationException("Messaging:Vonage:ApiKey nao configurado.");
        }

        if (string.IsNullOrWhiteSpace(options.ApiSecret))
        {
            throw new InvalidOperationException("Messaging:Vonage:ApiSecret nao configurado.");
        }

        if (string.IsNullOrWhiteSpace(options.WhatsAppFrom))
        {
            throw new InvalidOperationException("Messaging:Vonage:WhatsAppFrom nao configurado.");
        }
    }
}
