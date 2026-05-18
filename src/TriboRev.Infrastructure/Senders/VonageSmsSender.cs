using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TriboRev.Application.Models;
using TriboRev.Infrastructure.Options;

namespace TriboRev.Infrastructure.Senders;

public sealed class VonageSmsSender(
    HttpClient httpClient,
    IOptions<MessagingProviderOptions> options,
    ILogger<VonageSmsSender> logger)
{
    public async Task SendAsync(SmsMessage message, CancellationToken cancellationToken)
    {
        var vonageOptions = options.Value.Vonage;
        ValidateRequiredOptions(vonageOptions);

        httpClient.BaseAddress = new Uri(vonageOptions.BaseUrl);

        var payload = new Dictionary<string, string>
        {
            ["api_key"] = vonageOptions.ApiKey,
            ["api_secret"] = vonageOptions.ApiSecret,
            ["from"] = vonageOptions.SmsFrom,
            ["to"] = message.To,
            ["text"] = message.Body,
            ["type"] = ContainsNonAscii(message.Body) ? "unicode" : "text"
        };

        using var content = new FormUrlEncodedContent(payload);
        using var response = await httpClient.PostAsync("/sms/json", content, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var rawError = await response.Content.ReadAsStringAsync(cancellationToken);
            logger.LogError(
                "Falha ao enviar SMS via Vonage para {To}. HttpStatus: {StatusCode}. Response: {Response}",
                message.To,
                (int)response.StatusCode,
                rawError);
            throw new InvalidOperationException($"Falha no envio SMS via Vonage. HTTP {(int)response.StatusCode}.");
        }

        var apiResponse = await response.Content.ReadFromJsonAsync<VonageSmsApiResponse>(cancellationToken: cancellationToken);
        var firstMessage = apiResponse?.Messages?.FirstOrDefault();

        if (firstMessage is null)
        {
            throw new InvalidOperationException("Resposta da Vonage sem detalhes da mensagem.");
        }

        if (!string.Equals(firstMessage.Status, "0", StringComparison.Ordinal))
        {
            logger.LogError(
                "Falha ao enviar SMS via Vonage para {To}. Status: {Status}. ErrorText: {ErrorText}",
                message.To,
                firstMessage.Status,
                firstMessage.ErrorText);
            throw new InvalidOperationException(
                $"Falha no envio SMS via Vonage. Status: {firstMessage.Status}. Error: {firstMessage.ErrorText}");
        }
    }

    private static bool ContainsNonAscii(string value)
    {
        return value.Any(ch => ch > 127);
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

        if (string.IsNullOrWhiteSpace(options.SmsFrom))
        {
            throw new InvalidOperationException("Messaging:Vonage:SmsFrom nao configurado.");
        }
    }

    private sealed class VonageSmsApiResponse
    {
        public List<VonageSmsMessageResult> Messages { get; set; } = [];
    }

    private sealed class VonageSmsMessageResult
    {
        public string Status { get; set; } = string.Empty;

        [System.Text.Json.Serialization.JsonPropertyName("error-text")]
        public string ErrorText { get; set; } = string.Empty;
    }
}
